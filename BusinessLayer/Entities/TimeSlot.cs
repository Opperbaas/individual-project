namespace BusinessLayer.Entities;


public sealed class TimeSlot
{
    private TimeSlot()
    {
    }

    public TimeSlot(
        SportEvent eventEntity,
        DateOnly slotDate,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        Event = eventEntity;
        UpdateTimeRange(slotDate, startTime, endTime);
    }

    public int TimeSlotId { get; }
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