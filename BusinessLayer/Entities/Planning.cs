namespace BusinessLayer.Entities;


public sealed class Planning
{
    // Reminder: Consider a private setter to prevent application code from changing the database ID.
    public int PlanningId { get; set; }

    // Reminder: Consider a private setter if this planning should stay linked to its original event.
    public int EventId { get; set; }

    // Reminder: Consider a private setter if the creator should not change after creation.
    public int CreatedByUserId { get; set; }

    // Reminder: Consider a private setter if name changes should be checked first.
    public string Name { get; set; } = "";

    // Reminder: Consider a private setter so status changes can be validated.
    public string Status { get; set; } = "";

    // Reminder: Consider a private setter because this value is set when the plan is created.
    public bool IsAiGenerated { get; set; }

    // Reminder: Consider a private setter because this timestamp is set when the plan is created.
    public DateTime CreatedAt { get; set; }

    // Reminder: Consider private setters if these links should not change after creation.
    public SportEvent Event { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public ICollection<ActivitySchedule> ActivitySchedules { get; set; } = new List<ActivitySchedule>();
}