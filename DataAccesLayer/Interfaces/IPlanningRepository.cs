using BusinessLayer.Entities;

namespace DataAccesLayer.Interfaces;


public interface IPlanningRepository
{
  Task<Planning> CreateAsync(Planning planning);
}


