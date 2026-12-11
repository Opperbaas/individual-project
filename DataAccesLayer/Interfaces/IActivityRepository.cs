using BusinessLayer.Entities;

namespace DataAccesLayer.Interfaces;

public interface IActivityRepository
{
    Task<Activity> CreateAsync(Activity activity);
    Task<Activity?> GetByIdAsync(int activityId);
    Task<IReadOnlyList<Activity>> GetByEventIdAsync(int eventId);
    Task UpdateAsync(
        int activityId,
        string activityName,
        string activityType,
        string description,
        int maxParticipants);
    Task DeleteAsync(int activityId);
}
