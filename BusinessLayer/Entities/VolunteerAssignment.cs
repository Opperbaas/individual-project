namespace BusinessLayer.Entities;

public sealed class VolunteerAssignment
{
    private VolunteerAssignment()
    {
    }

    public VolunteerAssignment(int userId, int activityScheduleId)
    {
        UserId = userId;
        ActivityScheduleId = activityScheduleId;
    }

    public int AssignmentId { get; private set; }
    public int UserId { get; private set; }
    public int ActivityScheduleId { get; private set; }

    public ActivitySchedule ActivitySchedule { get; private set; } = null!;
    public User User { get; private set; } = null!;
}
