using BusinessLayer.Entities;
using BusinessLayer.Interfaces;
using DataAccesLayer.Interfaces;
using BusinessLayer.Services;

namespace BusinessLayer.Tests;

public sealed class ActivityServiceTests
{
    [Fact]
    public async Task CreateAsync_LoadsEventAndAssignsItAsNavigation()
    {
        var sportEvent = new SportEvent(
            "Sportdag",
            "",
            new DateTime(2026, 6, 1),
            new DateTime(2026, 6, 1));
        var eventRepository = new FakeSportEventRepository(sportEvent);
        var activityRepository = new FakeActivityRepository();
        var service = new ActivityService(activityRepository, eventRepository);

        var result = await service.CreateAsync(
            12,
            "  Sprint  ",
            "  Atletiek  ",
            "  Korte afstand  ",
            20);

        Assert.Equal(12, eventRepository.RequestedEventId);
        Assert.Same(sportEvent, result.Event);
        Assert.Same(result, activityRepository.CreatedActivity);
        Assert.Equal("Sprint", result.ActivityName);
        Assert.Equal("Atletiek", result.ActivityType);
        Assert.Equal("Korte afstand", result.Description);
    }

    [Fact]
    public async Task CreateAsync_ThrowsWhenEventDoesNotExist()
    {
        var eventRepository = new FakeSportEventRepository(null);
        var activityRepository = new FakeActivityRepository();
        var service = new ActivityService(activityRepository, eventRepository);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(12, "Sprint", "Atletiek", "", 20));

        Assert.Null(activityRepository.CreatedActivity);
    }

    private sealed class FakeSportEventRepository(SportEvent? sportEvent) : ISportEventRepository
    {
        public int RequestedEventId { get; private set; }

        public Task<SportEvent?> GetByIdAsync(int eventId)
        {
            RequestedEventId = eventId;
            return Task.FromResult(sportEvent);
        }

        public Task<SportEvent> CreateAsync(SportEvent value) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<SportEvent>> GetAllAsync() =>
            throw new NotSupportedException();

        public Task UpdateAsync(
            int eventId,
            string eventName,
            string description,
            DateTime startDate,
            DateTime endDate) =>
            throw new NotSupportedException();

        public Task DeleteAsync(int eventId) =>
            throw new NotSupportedException();
    }

    private sealed class FakeActivityRepository : IActivityRepository
    {
        public Activity? CreatedActivity { get; private set; }

        public Task<Activity> CreateAsync(Activity activity)
        {
            CreatedActivity = activity;
            return Task.FromResult(activity);
        }

        public Task<Activity?> GetByIdAsync(int activityId) =>
            throw new NotSupportedException();

        public Task<IReadOnlyList<Activity>> GetByEventIdAsync(int eventId) =>
            throw new NotSupportedException();

        public Task UpdateAsync(
            int activityId,
            string activityName,
            string activityType,
            string description,
            int maxParticipants) =>
            throw new NotSupportedException();

        public Task DeleteAsync(int activityId) =>
            throw new NotSupportedException();
    }
}
