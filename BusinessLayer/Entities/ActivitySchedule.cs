namespace BusinessLayer.Entities;

public sealed class ActivitySchedule
{
    private ActivitySchedule()
    {
    }

    public ActivitySchedule(
        int activityId,
        int locationId,
        int timeSlotId,
        int planningId)
    {
        ActivityId = activityId;
        LocationId = locationId;
        TimeSlotId = timeSlotId;
        PlanningId = planningId;
    }

    public int ActivityScheduleId { get; private set; }
    public int ActivityId { get; private set; }
    public int LocationId { get; private set; }
    public int TimeSlotId { get; private set; }
    public int PlanningId { get; private set; }
    public Activity Activity { get; private set; } = null!;
    public Location Location { get; private set; } = null!;
    public TimeSlot TimeSlot { get; private set; } = null!;
    public Planning Planning { get; private set; } = null!;
    public ICollection<VolunteerAssignment> VolunteerAssignments { get; private set; }
        = new List<VolunteerAssignment>();
    public ICollection<Registration> Registrations { get; private set; }
        = new List<Registration>();

    public void ChangePlacement(int locationId, int timeSlotId)
    {
        LocationId = locationId;
        TimeSlotId = timeSlotId;
    }
}
