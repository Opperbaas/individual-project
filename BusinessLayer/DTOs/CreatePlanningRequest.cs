namespace BusinessLayer.DTOs;

public sealed record CreatePlanningRequest(
    int EventId,
    int CreatedByUserId,
    string Name,
    bool IsAiGenerated);
