namespace BusinessLayer.Entities;


public sealed class Planning
{
    private Planning()
    {
    }

    public Planning(
        SportEvent eventEntity,
        User createdByUser,
        string name,
        string status,
        bool isAiGenerated,
        DateTime createdAt)
    {
        Event = eventEntity;
        CreatedByUser = createdByUser;
        Name = name;
        Status = status;
        IsAiGenerated = isAiGenerated;
        CreatedAt = createdAt;
    }

    public int PlanningId { get; }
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