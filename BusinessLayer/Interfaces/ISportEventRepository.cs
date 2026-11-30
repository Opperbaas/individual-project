using BusinessLayer.Entities;

namespace BusinessLayer.Interfaces;

public interface ISportEventRepository
{
    Task<SportEvent> CreateAsync(SportEvent sportEvent);
    Task<IReadOnlyList<SportEvent>> GetAllAsync();
    Task<SportEvent?> GetByIdAsync(int eventId);
    Task UpdateAsync(SportEvent sportEvent);
    Task DeleteAsync(int eventId);
}
