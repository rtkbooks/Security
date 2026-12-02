namespace Security.Identity.Dtos;

public class SignUpRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; }  = string.Empty;
}