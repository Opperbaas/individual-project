namespace BusinessLayer.Entities; 


public sealed class Activity
{
    private Activity()
    {
    }

    public Activity(
        int eventId,
        string activityName,
        string activityType,
        string description,
        int maxParticipants)
    {
        EventId = eventId;
        UpdateDetails(activityName, activityType, description, maxParticipants);
    }

    public int ActivityId { get; private set; }
    public int EventId { get; private set; }
    public int MaxParticipants { get; private set; }
    public string ActivityName { get; private set; } = "";
    public string ActivityType { get; private set; } = "";
    public string Description { get; private set; } = "";
    public SportEvent Event { get; private set; } = null!;
    public ICollection<ActivitySchedule> ActivitySchedules { get; private set; } = new List<ActivitySchedule>();

    // TODO: Overweeg hier validatie toe te voegen voor regels die altijd moeten gelden.
    public void UpdateDetails(
        string activityName,
        string activityType,
        string description,
        int maxParticipants)
    {
        ActivityName = activityName;
        ActivityType = activityType;
        Description = description;
        MaxParticipants = maxParticipants;
    }
}