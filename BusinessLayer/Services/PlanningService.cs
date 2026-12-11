using BusinessLayer.Entities;
using BusinessLayer.Interfaces;
using DataAccesLayer.Interfaces;
using BusinessLayer.DTOs;

namespace BusinessLayer.Services;

public sealed class PlanningService : IPlanningService
{
    private readonly IPlanningRepository _planningRepository;
    private readonly ISportEventRepository _sportEventRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly PlanningValidationService _planningValidationService;

    public PlanningService(
        IPlanningRepository planningRepository,
        ISportEventRepository sportEventRepository,
        IAccountRepository accountRepository,
        PlanningValidationService planningValidationService)
    {
        _planningRepository = planningRepository;
        _sportEventRepository = sportEventRepository;
        _accountRepository = accountRepository;
        _planningValidationService = planningValidationService;
    }

    public async Task<Planning> CreateAsync(CreatePlanningRequest request)
    {
        _planningValidationService.ValidateCreateRequest(request);

        var sportEvent = await _sportEventRepository.GetByIdAsync(request.EventId)
            ?? throw new KeyNotFoundException("Het sportevenement bestaat niet.");
        var createdByUser = await _accountRepository.GetUserByIdAsync(request.CreatedByUserId)
            ?? throw new KeyNotFoundException("De gebruiker bestaat niet.");

        var planning = new Planning(
            sportEvent,
            createdByUser,
            request.Name.Trim(),
            "Draft",
            request.IsAiGenerated,
            DateTime.UtcNow);

        return await _planningRepository.CreateAsync(planning);
    }
}

