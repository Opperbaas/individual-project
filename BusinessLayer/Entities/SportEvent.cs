namespace BusinessLayer.Entities;

public sealed class SportEvent
{
    private SportEvent()
    {
    }

    public SportEvent(
        string eventName,
        string description,
        DateTime startDate,
        DateTime endDate)
    {
        UpdateDetails(eventName, description, startDate, endDate);
    }

    public int EventId { get; private set; }
    public string EventName { get; private set; } = "";
    public string Description { get; private set; } = "";
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }

    public ICollection<Activity> Activities { get; private set; } = new List<Activity>();
    public ICollection<TimeSlot> TimeSlots { get; private set; } = new List<TimeSlot>();
    public ICollection<Planning> Plannings { get; private set; } = new List<Planning>();

    public void UpdateDetails(
        string eventName,
        string description,
        DateTime startDate,
        DateTime endDate)
    {
        EventName = eventName;
        Description = description;
        StartDate = startDate;
        EndDate = endDate;
    }
}