using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Security.WithoutIdentity;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

builder.Services
    .AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy =>
    {
        policy.RequireRole("Admin");
    });

builder.Services.AddSingleton<ApplicationDbContext>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

#region [- Sign Up -]

app.MapPost("/sign-up", (
    SignUpDto request,
    ApplicationDbContext dbContext,
    IPasswordHasher<User> passwordHasher) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) ||
        string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest("username and password are required.");
    }

    var username = request.Username.Trim();

    lock (dbContext.Users)
    {
        if (dbContext.Users.Any(user =>
                string.Equals(user.Username, username, StringComparison.OrdinalIgnoreCase)))
        {
            return Results.Conflict("An account with this username already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username =  username,
            Name =  request.Name,
            Role =  request.Role,
        };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);
        dbContext.Users.Add(user);
        
        return Results.StatusCode(StatusCodes.Status200OK);
    }
});

#endregion

#region [- Sign In -]

app.MapPost("/sign-in", async (
    SignInDto request,
    HttpContext context,
    ApplicationDbContext dbContext,
    IPasswordHasher<User> passwordHasher) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) ||
        string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest("Username and password are required.");
    }

    var username = request.Username.Trim();

    User? user;
    lock (dbContext.Users)
    {
        user = dbContext.Users.FirstOrDefault(candidate =>
            string.Equals(candidate.Username, username, StringComparison.OrdinalIgnoreCase));
    }

    if (user is null ||
        passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
        == PasswordVerificationResult.Failed)
    {
        return Results.Unauthorized();
    }

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var identity = new ClaimsIdentity(claims, "Cookies");
    await context.SignInAsync("Cookies", new ClaimsPrincipal(identity));

    return Results.Ok("Signed in");
});

#endregion

#region [- Sign Out -]

app.MapPost("/sign-out", async (HttpContext context) =>
{
    await context.SignOutAsync("Cookies");

    return Results.Ok("Signed out");
});

#endregion

#region [- Public -]

app.MapGet("/public", () => Results.Ok(new
{
    message = "This endpoint is accessible without signing in."
}));

#endregion

#region [- Profile -]

app.MapGet("/profile", (
        HttpContext context,
        ApplicationDbContext dbContext) =>
    {
        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        User? user;
        lock (dbContext.Users)
        {
            user = dbContext.Users.FirstOrDefault(candidate => candidate.Id == userId);
        }

        if (user is null)
        {
            return Results.NotFound(new { message = "User account not found." });
        }

        return Results.Ok(new
        {
            id = user.Id,
            username = user.Username,
            name = user.Name,
            role = user.Role
        });
    })
    .RequireAuthorization();

#endregion

#region [- Admin -]

app.MapGet("/admin", (HttpContext context) => Results.Ok(new
    {
        message = "Access granted to the admin panel.",
        name = context.User.Identity?.Name,
        requiredRole = "Admin"
    }))
    .RequireAuthorization("AdminOnly");

#endregion

app.Run();