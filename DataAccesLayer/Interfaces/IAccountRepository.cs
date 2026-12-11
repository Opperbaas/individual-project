using DataAccesLayer.DTOs;
using BusinessLayer.Entities;

namespace DataAccesLayer.Interfaces;

public interface IAccountRepository
{
    Task<User?> GetUserByIdAsync(int userId);
    Task<AccountUserRecord?> FindByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task CreateAsync(string name, string email, string passwordHash);
}
