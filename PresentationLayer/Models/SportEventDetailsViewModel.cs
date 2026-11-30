namespace PresentationLayer.Models;

public sealed class SportEventDetailsViewModel
{
    public int EventId { get; set; }
    public string EventName { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public IReadOnlyList<SportEventActivityViewModel> Activities { get; set; } = [];
}

public sealed class SportEventActivityViewModel
{
    public string ActivityName { get; set; } = "";
    public string ActivityType { get; set; } = "";
    public string Description { get; set; } = "";
    public int MaxParticipants { get; set; }
}
