using BusinessLayer.Enums;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers;

public sealed class SportEventController : Controller
{
    private readonly ISportEventService _sportEventService;
    private readonly IActivityService _activityService;

    public SportEventController(
        ISportEventService sportEventService,
        IActivityService activityService)
    {
        _sportEventService = sportEventService;
        _activityService = activityService;
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Organizer)]
    public IActionResult Create()
    {
        return View("~/Views/SportEvent/Create.cshtml");
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Organizer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSportEventViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/SportEvent/Create.cshtml", model);
        }

        try
        {
            var sportEvent = await _sportEventService.CreateAsync(
                model.EventName,
                model.Description,
                model.StartDate,
                model.EndDate);

            return RedirectToAction(nameof(Index));
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("~/Views/SportEvent/Create.cshtml", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var sportEvents = await _sportEventService.GetAllAsync();
        var model = sportEvents
            .Select(sportEvent => new SportEventViewModel
            {
                EventId = sportEvent.EventId,
                EventName = sportEvent.EventName,
                Description = sportEvent.Description,
                StartDate = sportEvent.StartDate,
                EndDate = sportEvent.EndDate
            })
            .ToList();

        return View("~/Views/SportEvent/Index.cshtml", model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var sportEvent = await _sportEventService.GetByIdAsync(id);
        if (sportEvent is null)
        {
            return NotFound();
        }

        var activities = await _activityService.GetByEventIdAsync(id);
        var model = new SportEventDetailsViewModel
        {
            EventId = sportEvent.EventId,
            EventName = sportEvent.EventName,
            Description = sportEvent.Description,
            StartDate = sportEvent.StartDate,
            EndDate = sportEvent.EndDate,
            Activities = activities.Select(activity =>
                new SportEventActivityViewModel
                {
                    ActivityName = activity.ActivityName,
                    ActivityType = activity.ActivityType,
                    Description = activity.Description,
                    MaxParticipants = activity.MaxParticipants
                }).ToList()
        };

        return View("~/Views/SportEvent/Details.cshtml", model);
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Organizer)]
    public async Task<IActionResult> Manage(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var sportEvent = await _sportEventService.GetByIdAsync(id);
        if (sportEvent is null)
        {
            return NotFound();
        }

        var activities = await _activityService.GetByEventIdAsync(id);

        var model = new ManageSportEventViewModel
        {
            EventId = sportEvent.EventId,
            EventName = sportEvent.EventName,
            Description = sportEvent.Description,
            StartDate = sportEvent.StartDate,
            EndDate = sportEvent.EndDate,
            Activities = activities
        };

        return View("~/Views/SportEvent/Manage.cshtml", model);
    }

    [HttpGet]
    [Authorize(Roles = RoleNames.Organizer)]
    public async Task<IActionResult> Edit(int id)
    {
        var sportEvent = await _sportEventService.GetByIdAsync(id);
        if (sportEvent is null)
        {
            return NotFound();
        }

        return View("~/Views/SportEvent/Edit.cshtml",
            new CreateSportEventViewModel
            {
                EventId = sportEvent.EventId,
                EventName = sportEvent.EventName,
                Description = sportEvent.Description,
                StartDate = sportEvent.StartDate,
                EndDate = sportEvent.EndDate
            });
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Organizer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CreateSportEventViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/SportEvent/Edit.cshtml", model);
        }

        try
        {
            await _sportEventService.UpdateAsync(
                model.EventId,
                model.EventName,
                model.Description,
                model.StartDate,
                model.EndDate);
            return RedirectToAction(nameof(Manage), new { id = model.EventId });
        }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("~/Views/SportEvent/Edit.cshtml", model);
        }
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Organizer)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _sportEventService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Het evenement is verwijderd.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException exception)
        {
            TempData["ErrorMessage"] = exception.Message;
            return RedirectToAction(nameof(Manage), new { id });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
