using BusinessLayer.Interfaces;
using BusinessLayer.Entities;
using DataAccesLayer.Database;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLayer.Repositories;


public sealed class SqlLocationRepository(ApplicationDbContext dbContext) : ILocationRepository
{
    public async Task<Location> CreateAsync(Location location)
    {
        ArgumentNullException.ThrowIfNull(location);

        dbContext.Locations.Add(location);
        await dbContext.SaveChangesAsync();

        return location;
    }

    public Task<Location?> GetByIdAsync(int locationId)
    {
        return dbContext.Locations
            .AsNoTracking()
            .SingleOrDefaultAsync(location => location.LocationId == locationId);
    }

    public async Task<IReadOnlyList<Location>> GetAllAsync()
    {
        return await dbContext.Locations
            .AsNoTracking()
            .OrderBy(location => location.Name)
            .ToListAsync();
    }

    public async Task UpdateAsync(Location location)
    {
        ArgumentNullException.ThrowIfNull(location);
        var existing = await dbContext.Locations
            .SingleOrDefaultAsync(item => item.LocationId == location.LocationId)
            ?? throw new KeyNotFoundException("De locatie bestaat niet.");

        existing.Name = location.Name;
        existing.LocationType = location.LocationType;
        existing.Capacity = location.Capacity;
        existing.Description = location.Description;
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int locationId)
    {
        var existing = await dbContext.Locations
            .SingleOrDefaultAsync(item => item.LocationId == locationId)
            ?? throw new KeyNotFoundException("De locatie bestaat niet.");

        var isInUse = await dbContext.ActivitySchedules
            .AnyAsync(schedule => schedule.LocationId == locationId);

        if (isInUse)
        {
            throw new InvalidOperationException(
                "De locatie kan niet worden verwijderd omdat deze in een planning wordt gebruikt.");
        }

        dbContext.Locations.Remove(existing);
        await dbContext.SaveChangesAsync();
    }
  

}
