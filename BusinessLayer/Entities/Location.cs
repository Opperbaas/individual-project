namespace BusinessLayer.Entities;


public sealed class Location
{
    private Location()
    {
    }

    public Location(
        string name,
        string locationType,
        int capacity,
        string description)
    {
        UpdateDetails(name, locationType, capacity, description);
    }

    public int LocationId { get; private set; }
    public string Name { get; private set; } = "";
    public string LocationType { get; private set; } = "";
    public int Capacity { get; private set; }
    public string Description { get; private set; } = "";

    public ICollection<ActivitySchedule> ActivitySchedules { get; private set; }
        = new List<ActivitySchedule>();

    public void UpdateDetails(
        string name,
        string locationType,
        int capacity,
        string description)
    {
        Name = name;
        LocationType = locationType;
        Capacity = capacity;
        Description = description;
    }
}