using BusinessLayer.Entities;

namespace BusinessLayer.Interfaces;

public interface ISportEventService
{
    Task<SportEvent> CreateAsync(
        string eventName,
        string description,
        DateTime startDate,
        DateTime endDate);
    Task<IReadOnlyList<SportEvent>> GetAllAsync();
    Task<SportEvent?> GetByIdAsync(int eventId);
    Task UpdateAsync(
        int eventId,
        string eventName,
        string description,
        DateTime startDate,
        DateTime endDate);
    Task DeleteAsync(int eventId);
}
