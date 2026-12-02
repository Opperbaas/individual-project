namespace BusinessLayer.Entities;

public sealed class User
{
    private User()
    {
    }

    public User(int roleId, string name, string email, string passwordHash)
    {
        RoleId = roleId;
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
    }

    public int UserId { get; private set; }
    public int RoleId { get; private set; }
    public string Name { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string PasswordHash { get; private set; } = "";

    public Role Role { get; private set; } = null!;
    public ICollection<Availability> Availabilities { get; private set; } = new List<Availability>();
    public ICollection<Registration> Registrations { get; private set; } = new List<Registration>();
    public ICollection<VolunteerAssignment> VolunteerAssignments { get; private set; }
        = new List<VolunteerAssignment>();
    public ICollection<Planning> CreatedPlannings { get; private set; } = new List<Planning>();

    public void UpdateProfile(string name, string email)
    {
        Name = name;
        Email = email;
    }

    public void ChangePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }

    public void ChangeRole(int roleId)
    {
        RoleId = roleId;
    }
}