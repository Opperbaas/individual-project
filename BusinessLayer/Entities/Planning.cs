namespace BusinessLayer.Entities;


public sealed class Planning
{
    private Planning()
    {
    }

    public Planning(
        int eventId,
        int createdByUserId,
        string name,
        string status,
        bool isAiGenerated,
        DateTime createdAt)
    {
        EventId = eventId;
        CreatedByUserId = createdByUserId;
        Name = name;
        Status = status;
        IsAiGenerated = isAiGenerated;
        CreatedAt = createdAt;
    }

    public int PlanningId { get; private set; }
    public int EventId { get; private set; }
    public int CreatedByUserId { get; private set; }
    public string Name { get; private set; } = "";
    public string Status { get; private set; } = "";
    public bool IsAiGenerated { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public SportEvent Event { get; private set; } = null!;
    public User CreatedByUser { get; private set; } = null!;
    public ICollection<ActivitySchedule> ActivitySchedules { get; private set; }
        = new List<ActivitySchedule>();

    public void Rename(string name)
    {
        Name = name;
    }

    public void ChangeStatus(string status)
    {
        Status = status;
    }
}