namespace Security.WithoutIdentity;

internal sealed class ApplicationDbContext
{
    public List<User> Users { get; set; } = [];
}