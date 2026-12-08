using BusinessLayer.DTOs;

namespace BusinessLayer.Services;

public sealed class PlanningValidationService
{
    public void ValidateCreateRequest(CreatePlanningRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.EventId <= 0)
        {
            throw new ArgumentException(
                "Het sportevenement is ongeldig.",
                nameof(request.EventId));
        }

        if (request.CreatedByUserId <= 0)
        {
            throw new ArgumentException(
                "De gebruiker is ongeldig.",
                nameof(request.CreatedByUserId));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException(
                "Een planning moet een naam hebben.",
                nameof(request.Name));
        }

        if (request.Name.Trim().Length > 200)
        {
            throw new ArgumentException(
                "De naam van een planning mag maximaal 200 tekens bevatten.",
                nameof(request.Name));
        }
    }
}
