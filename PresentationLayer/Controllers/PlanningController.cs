using System.Security.Claims;
using BusinessLayer.DTOs;
using SharedModels.Enums;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers;

[Authorize(Roles = RoleNames.Organizer)]
public sealed class PlanningController : Controller
{
    private readonly IPlanningService _planningService;
    private readonly ISportEventService _sportEventService;

    public PlanningController(
        IPlanningService planningService,
        ISportEventService sportEventService)
    {
        _planningService = planningService;
        _sportEventService = sportEventService;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new PlanningViewModel();
        await PopulateEventsAsync(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PlanningViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateEventsAsync(model);
            return View(model);
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdValue, out var createdByUserId))
        {
            return Forbid();
        }

        try
        {
            await _planningService.CreateAsync(new CreatePlanningRequest(
                model.EventId,
                createdByUserId,
                model.Name,
                IsAiGenerated: false));
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await PopulateEventsAsync(model);
            return View(model);
        }
        catch (KeyNotFoundException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await PopulateEventsAsync(model);
            return View(model);
        }

        return RedirectToAction(
            "Manage",
            "SportEvent",
            new { id = model.EventId });
    }

    private async Task PopulateEventsAsync(PlanningViewModel model)
    {
        var events = await _sportEventService.GetAllAsync();
        model.Events = events
            .Select(sportEvent => new SelectListItem(
                sportEvent.EventName,
                sportEvent.EventId.ToString()))
            .ToList();
    }
}