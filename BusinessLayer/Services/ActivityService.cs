using BusinessLayer.Entities;
using BusinessLayer.Interfaces;
using DataAccesLayer.Interfaces;

namespace BusinessLayer.Services;

public sealed class ActivityService : IActivityService
{
    private readonly IActivityRepository _activityRepository;
    private readonly ISportEventRepository _sportEventRepository;

    public ActivityService(
        IActivityRepository activityRepository,
        ISportEventRepository sportEventRepository)
    {
        _activityRepository = activityRepository;
        _sportEventRepository = sportEventRepository;
    }

    public async Task<Activity> CreateAsync(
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

        var sportEvent = await _sportEventRepository.GetByIdAsync(eventId)
            ?? throw new ArgumentException(
                "Het sportevenement is ongeldig.",
                nameof(eventId));

        return await _activityRepository.CreateAsync(new Activity(
            sportEvent,
            activityName.Trim(),
            activityType.Trim(),
            description?.Trim() ?? "",
            maxParticipants));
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

        await _activityRepository.UpdateAsync(
            activityId,
            activityName.Trim(),
            activityType.Trim(),
            description?.Trim() ?? "",
            maxParticipants);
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
