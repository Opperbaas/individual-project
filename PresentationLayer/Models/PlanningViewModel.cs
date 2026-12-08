using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PresentationLayer.Models;

public sealed class PlanningViewModel
{
    [Range(1, int.MaxValue)]
    [Display(Name = "Sportevenement")]
    public int EventId { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Naam")]
    public string Name { get; set; } = "";

    public List<SelectListItem> Events { get; set; } = new();
}