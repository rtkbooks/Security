namespace Security.Presentation;

internal sealed class ApplicationDbContext
{
    public List<User> Users { get; set; } = [];
}