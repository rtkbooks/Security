using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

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

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/login", async (HttpContext context) =>
{
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, "1"),
        new(ClaimTypes.Name, "Alice"),
            new(ClaimTypes.Role, "Customer")
    };

    var identity = new ClaimsIdentity(claims, "Cookies");
    var principal = new ClaimsPrincipal(identity);

    await context.SignInAsync("Cookies", principal);

    return Results.Ok("Logged in");
});

app.MapPost("/logout", async (HttpContext context) =>
{
    await context.SignOutAsync("Cookies");

    return Results.Ok("Logged out");
});

app.MapGet("/public", () => "Public");

app.MapGet("/profile", (HttpContext context) => new
    {
        Name = context.User.Identity?.Name,
        IsAuthenticated = context.User.Identity?.IsAuthenticated
    })
    .RequireAuthorization();

app.MapGet("/admin", () => "Admin Panel")
    .RequireAuthorization("AdminOnly");

app.Run();