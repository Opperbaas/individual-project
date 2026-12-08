using BusinessLayer.Entities;

namespace BusinessLayer.Interfaces;


public interface IPlanningRepository
{
  Task<Planning> CreateAsync(Planning planning);
}


