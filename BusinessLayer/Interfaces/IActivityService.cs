using BusinessLayer.Entities;

namespace BusinessLayer.Interfaces;

public interface IActivityService
{
    Task<Activity> CreateAsync(
        int eventId,
        string activityName,
        string activityType,
        string description,
        int maxParticipants);

    Task<Activity?> GetByIdAsync(int activityId);
    Task<IReadOnlyList<Activity>> GetByEventIdAsync(int eventId);
    Task UpdateAsync(
        int activityId,
        int eventId,
        string activityName,
        string activityType,
        string description,
        int maxParticipants);
    Task DeleteAsync(int activityId);
}
