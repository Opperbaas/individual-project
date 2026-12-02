namespace BusinessLayer.Entities;


public sealed class TimeSlot
{
    private TimeSlot()
    {
    }

    public TimeSlot(
        int eventId,
        DateOnly slotDate,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        EventId = eventId;
        UpdateTimeRange(slotDate, startTime, endTime);
    }

    public int TimeSlotId { get; private set; }
    public int EventId { get; private set; }
    public DateOnly SlotDate { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }

    public SportEvent Event { get; private set; } = null!;
    public ICollection<ActivitySchedule> ActivitySchedules { get; private set; }
        = new List<ActivitySchedule>();

    public void UpdateTimeRange(
        DateOnly slotDate,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        SlotDate = slotDate;
        StartTime = startTime;
        EndTime = endTime;
    }
}