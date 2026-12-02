using BusinessLayer.Entities;
using BusinessLayer.Interfaces;
using DataAccesLayer.Database;
using Microsoft.EntityFrameworkCore;

namespace DataAccesLayer.Repositories;

public sealed class SqlActivityRepository : IActivityRepository
{
    private readonly ApplicationDbContext _dbContext;

    public SqlActivityRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Activity> CreateAsync(Activity activity)
    {
        ArgumentNullException.ThrowIfNull(activity);

        _dbContext.Activities.Add(activity);
        await _dbContext.SaveChangesAsync();

        return activity;
    }

    public Task<Activity?> GetByIdAsync(int activityId)
    {
        return _dbContext.Activities
            .AsNoTracking()
            .SingleOrDefaultAsync(activity => activity.ActivityId == activityId);
    }

    public async Task<IReadOnlyList<Activity>> GetByEventIdAsync(int eventId)
    {
        return await _dbContext.Activities
            .AsNoTracking()
            .Where(activity => activity.EventId == eventId)
            .OrderBy(activity => activity.ActivityName)
            .ToListAsync();
    }

    public async Task UpdateAsync(
        int activityId,
        string activityName,
        string activityType,
        string description,
        int maxParticipants)
    {
        var existing = await _dbContext.Activities
            .SingleOrDefaultAsync(item => item.ActivityId == activityId);
        if (existing is null)
        {
            throw new KeyNotFoundException("De activiteit bestaat niet.");
        }

        existing.UpdateDetails(
            activityName,
            activityType,
            description,
            maxParticipants);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(int activityId)
    {
        var existing = await _dbContext.Activities
            .SingleOrDefaultAsync(item => item.ActivityId == activityId);
        if (existing is null)
        {
            throw new KeyNotFoundException("De activiteit bestaat niet.");
        }

        if (await _dbContext.ActivitySchedules
                .AnyAsync(item => item.ActivityId == activityId))
        {
            throw new InvalidOperationException(
                "De activiteit kan niet worden verwijderd omdat deze in een planning wordt gebruikt.");
        }

        _dbContext.Activities.Remove(existing);
        await _dbContext.SaveChangesAsync();
    }
}
