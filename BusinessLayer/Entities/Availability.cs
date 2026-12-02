namespace BusinessLayer.Entities;

public sealed class Availability
{
    private Availability()
    {
    }

    public Availability(
        int userId,
        DateOnly availableDate,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        UserId = userId;
        UpdateTimeRange(availableDate, startTime, endTime);
    }

    public int AvailabilityId { get; private set; }
    public int UserId { get; private set; }
    public DateOnly AvailableDate { get; private set; }
    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }

    public User User { get; private set; } = null!;

    public void UpdateTimeRange(
        DateOnly availableDate,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        AvailableDate = availableDate;
        StartTime = startTime;
        EndTime = endTime;
    }
}
