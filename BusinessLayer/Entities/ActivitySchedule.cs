namespace BusinessLayer.Entities;

public sealed class ActivitySchedule
{
    private ActivitySchedule()
    {
    }

    public ActivitySchedule(
        Activity activity,
        Location location,
        TimeSlot timeSlot,
        Planning planning)
    {
        Activity = activity;
        Location = location;
        TimeSlot = timeSlot;
        Planning = planning;
    }

    public int ActivityScheduleId { get; }
    public Activity Activity { get; private set; } = null!;
    public Location Location { get; private set; } = null!;
    public TimeSlot TimeSlot { get; private set; } = null!;
    public Planning Planning { get; private set; } = null!;
    public ICollection<VolunteerAssignment> VolunteerAssignments { get; private set; }
        = new List<VolunteerAssignment>();
    public ICollection<Registration> Registrations { get; private set; }
        = new List<Registration>();

    public void ChangePlacement(Location location, TimeSlot timeSlot)
    {
        Location = location;
        TimeSlot = timeSlot;
    }
}
