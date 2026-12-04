namespace BusinessLayer.Entities;


public sealed class Registration
{
    private Registration()
    {
    }

    public Registration(
        User user,
        ActivitySchedule activitySchedule,
        DateTime registeredAt,
        string status)
    {
        User = user;
        ActivitySchedule = activitySchedule;
        RegisteredAt = registeredAt;
        Status = status;
    }

    public int RegistrationId { get; }
    public DateTime RegisteredAt { get; }
    public string Status { get; private set; } = "";

    public User User { get; private set; } = null!;
    public ActivitySchedule ActivitySchedule { get; private set; } = null!;

    public void ChangeStatus(string status)
    {
        Status = status;
    }
}