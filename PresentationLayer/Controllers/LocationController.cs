using BusinessLayer.Enums;
using BusinessLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers;

public sealed class LocationController : Controller
{
  private readonly ILocationService _locationService;

  public LocationController(ILocationService locationService)
  {
    _locationService = locationService;
  }

  [HttpGet]
  [Authorize(Roles = RoleNames.Organizer)]
  public IActionResult Create()
  {
    return View("~/Views/Location/Create.cshtml");
  }

  [HttpPost]
  [Authorize(Roles = RoleNames.Organizer)]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(LocationViewModel model)
  {
    if (!ModelState.IsValid)
    {
      return View("~/Views/Location/Create.cshtml", model);
    }

    try
    {
      await _locationService.CreateAsync(
        model.Name,
        model.LocationType,
        model.Capacity,
        model.Description);
      return RedirectToAction(nameof(Index));
    }
    catch (ArgumentException exception)
    {
      ModelState.AddModelError(string.Empty, exception.Message);
      return View("~/Views/Location/Create.cshtml", model);
    }
  }

  [HttpGet]
  [AllowAnonymous]
  public async Task<IActionResult> Index()
  {
    var locations = await _locationService.GetAllAsync();
    var model = new LocationViewModel
    {
      Locations = locations.Select(l => new LocationViewModel
      {
        LocationId = l.LocationId,
        Name = l.Name,
        LocationType = l.LocationType,
        Capacity = l.Capacity,
        Description = l.Description
      }).ToList()
    };

    return View("~/Views/Location/Index.cshtml", model);
  }

  [HttpGet]
  [AllowAnonymous]
  public async Task<IActionResult> Details(int locationId)
  {
    if (locationId <= 0)
    {
      return BadRequest("Een geldig locatie-ID is vereist.");
    }

    var location = await _locationService.GetByIdAsync(locationId);
    if (location is null)
    {
      return NotFound("Locatie niet gevonden.");
    }

    var model = new LocationViewModel
    {
      LocationId = location.LocationId,
      Name = location.Name,
      LocationType = location.LocationType,
      Capacity = location.Capacity,
      Description = location.Description
    };

    return View("~/Views/Location/Details.cshtml", model);
  }

  [HttpGet]
  [Authorize(Roles = RoleNames.Organizer)]
  public async Task<IActionResult> Edit(int locationId)
  {
    if (locationId <= 0)
    {
      return BadRequest("Een geldig locatie-ID is vereist.");
    }

    var location = await _locationService.GetByIdAsync(locationId);
    if (location is null)
    {
      return NotFound("Locatie niet gevonden.");
    }

    var model = new LocationViewModel
    {
      LocationId = location.LocationId,
      Name = location.Name,
      LocationType = location.LocationType,
      Capacity = location.Capacity,
      Description = location.Description
    };

    return View("~/Views/Location/Edit.cshtml", model);
  }

  [HttpPost]
  [Authorize(Roles = RoleNames.Organizer)]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit(LocationViewModel model)
  {
    if (!ModelState.IsValid)
    {
      return View("~/Views/Location/Edit.cshtml", model);
    }

    try
    {
      await _locationService.UpdateAsync(
        model.LocationId,
        model.Name,
        model.LocationType,
        model.Capacity,
        model.Description);
      return RedirectToAction(nameof(Index));
    }
    catch (ArgumentException exception)
    {
      ModelState.AddModelError(string.Empty, exception.Message);
      return View("~/Views/Location/Edit.cshtml", model);
    }
  }

  [HttpPost]
  [Authorize(Roles = RoleNames.Organizer)]
  public async Task<IActionResult> Delete(int locationId)
  {
    if (locationId <= 0)
    {
      return BadRequest("Een geldig locatie-ID is vereist.");
    }
    try
    {
      await _locationService.DeleteAsync(locationId);
      return RedirectToAction("Index", "Location");
    }
    catch (InvalidOperationException exception)
    {
      TempData["ErrorMessage"] = exception.Message;
      return RedirectToAction("Index", "Location");
    }
    catch (KeyNotFoundException)
    {
      return NotFound();
    }
  }

}
