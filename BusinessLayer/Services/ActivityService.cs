using BusinessLayer.Entities;
using BusinessLayer.Interfaces;

namespace BusinessLayer.Services;

public sealed class ActivityService : IActivityService
{
    private readonly IActivityRepository _activityRepository;

    public ActivityService(IActivityRepository activityRepository)
    {
        _activityRepository = activityRepository;
    }

    public Task<Activity> CreateAsync(
        int eventId,
        string activityName,
        string activityType,
        string description,
        int maxParticipants)
    {
        ValidateActivity(
            eventId,
            activityName,
            activityType,
            maxParticipants);

        return _activityRepository.CreateAsync(new Activity
        {
            EventId = eventId,
            ActivityName = activityName.Trim(),
            ActivityType = activityType.Trim(),
            Description = description?.Trim() ?? "",
            MaxParticipants = maxParticipants
        });
    }

    public Task<Activity?> GetByIdAsync(int activityId)
    {
        if (activityId <= 0)
        {
            throw new ArgumentException("De activiteit is ongeldig.");
        }

        return _activityRepository.GetByIdAsync(activityId);
    }

    public Task<IReadOnlyList<Activity>> GetByEventIdAsync(int eventId)
    {
        if (eventId <= 0)
        {
            throw new ArgumentException("Het sportevenement is ongeldig.", nameof(eventId));
        }

        return _activityRepository.GetByEventIdAsync(eventId);
    }

    public async Task UpdateAsync(
        int activityId,
        int eventId,
        string activityName,
        string activityType,
        string description,
        int maxParticipants)
    {
        if (activityId <= 0)
        {
            throw new ArgumentException("De activiteit is ongeldig.");
        }

        ValidateActivity(
            eventId,
            activityName,
            activityType,
            maxParticipants);

        await _activityRepository.UpdateAsync(new Activity
        {
            ActivityId = activityId,
            EventId = eventId,
            ActivityName = activityName.Trim(),
            ActivityType = activityType.Trim(),
            Description = description?.Trim() ?? "",
            MaxParticipants = maxParticipants
        });
    }

    public Task DeleteAsync(int activityId)
    {
        if (activityId <= 0)
        {
            throw new ArgumentException("De activiteit is ongeldig.");
        }

        return _activityRepository.DeleteAsync(activityId);
    }

    private static void ValidateActivity(
        int eventId,
        string activityName,
        string activityType,
        int maxParticipants)
    {
        if (eventId <= 0)
        {
            throw new ArgumentException(
                "Het sportevenement is ongeldig.",
                nameof(eventId));
        }

        if (string.IsNullOrWhiteSpace(activityName))
        {
            throw new ArgumentException(
                "Een activiteit moet een naam hebben.",
                nameof(activityName));
        }

        if (string.IsNullOrWhiteSpace(activityType))
        {
            throw new ArgumentException(
                "Een activiteit moet een type hebben.",
                nameof(activityType));
        }

        if (maxParticipants <= 0)
        {
            throw new ArgumentException(
                "Het maximum aantal deelnemers moet groter dan nul zijn.",
                nameof(maxParticipants));
        }
    }
}
