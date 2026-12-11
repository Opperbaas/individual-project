using BusinessLayer.Entities;

namespace DataAccesLayer.Interfaces;

public interface ISportEventRepository
{
    Task<SportEvent> CreateAsync(SportEvent sportEvent);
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
