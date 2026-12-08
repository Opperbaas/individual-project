using BusinessLayer.Entities;
using BusinessLayer.DTOs;

namespace BusinessLayer.Interfaces;

public interface IPlanningService
{
  Task<Planning> CreateAsync(CreatePlanningRequest request);
}