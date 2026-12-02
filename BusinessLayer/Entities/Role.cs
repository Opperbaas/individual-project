namespace BusinessLayer.Entities;

public sealed class Role
{
    private Role()
    {
    }

    public Role(string name, string? description)
    {
        UpdateDetails(name, description);
    }

    public int RoleId { get; private set; }
    public string Name { get; private set; } = "";
    public string? Description { get; private set; }
    public ICollection<User> Users { get; private set; } = new List<User>();

    public void UpdateDetails(string name, string? description)
    {
        Name = name;
        Description = description;
    }
}