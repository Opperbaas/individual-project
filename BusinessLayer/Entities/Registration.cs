namespace BusinessLayer.Entities;


public sealed class Registration
{
    private Registration()
    {
    }

    public Registration(
        int userId,
        int activityScheduleId,
        DateTime registeredAt,
        string status)
    {
        UserId = userId;
        ActivityScheduleId = activityScheduleId;
        RegisteredAt = registeredAt;
        Status = status;
    }

    public int RegistrationId { get; private set; }
    public int UserId { get; private set; }
    public int ActivityScheduleId { get; private set; }
    public DateTime RegisteredAt { get; private set; }
    public string Status { get; private set; } = "";

    public User User { get; private set; } = null!;
    public ActivitySchedule ActivitySchedule { get; private set; } = null!;

    public void ChangeStatus(string status)
    {
        Status = status;
    }
}