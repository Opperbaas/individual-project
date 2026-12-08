using BusinessLayer.DTOs;
using BusinessLayer.Entities;

namespace BusinessLayer.Interfaces;

public interface IAccountRepository
{
    Task<User?> GetUserByIdAsync(int userId);
    Task<AccountUserRecord?> FindByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task CreateAsync(string name, string email, string passwordHash);
}
