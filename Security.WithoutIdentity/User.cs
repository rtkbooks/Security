namespace Security.WithoutIdentity;

internal sealed class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; }  = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

internal sealed class SignUpDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; }  = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

internal sealed class SignInDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; }  = string.Empty;
}