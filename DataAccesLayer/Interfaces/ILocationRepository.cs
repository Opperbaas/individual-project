using BusinessLayer.Entities;

namespace DataAccesLayer.Interfaces;

public interface ILocationRepository
{
    Task<Location> CreateAsync(Location location);
    Task<Location?> GetByIdAsync(int locationId);
    Task<IReadOnlyList<Location>> GetAllAsync();
    Task UpdateAsync(
        int locationId,
        string locationName,
        string locationType,
        int capacity,
        string description);
    Task DeleteAsync(int locationId);
}