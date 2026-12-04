namespace BusinessLayer.Entities;

public sealed class VolunteerAssignment
{
    private VolunteerAssignment()
    {
    }

    public VolunteerAssignment(User user, ActivitySchedule activitySchedule)
    {
        User = user;
        ActivitySchedule = activitySchedule;
    }

    public int AssignmentId { get; }

    public ActivitySchedule ActivitySchedule { get; private set; } = null!;
    public User User { get; private set; } = null!;
}
