using BusinessLayer.Entities;
using DataAccesLayer.DTOs;
using DataAccesLayer.Interfaces;
using DataAccesLayer.Database;
using Microsoft.EntityFrameworkCore;
using SharedModels.Enums;

namespace DataAccesLayer.Repositories;

public sealed class SqlAccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _dbContext;

    public SqlAccountRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<User?> GetUserByIdAsync(int userId)
    {
        return _dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(user => user.UserId == userId);
    }

    public Task<AccountUserRecord?> FindByEmailAsync(string email)
    {
        return _dbContext.Users
            .Where(user => user.Email == email)
            .Select(user => new AccountUserRecord
            {
                UserId = user.UserId,
                RoleId = user.Role.RoleId,
                Name = user.Name,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                RoleName = user.Role.Name
            })
            .SingleOrDefaultAsync();
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return _dbContext.Users.AnyAsync(user => user.Email == email);
    }

    public async Task CreateAsync(string name, string email, string passwordHash)
    {
        var role = await _dbContext.Roles
            .Where(role => role.Name == RoleNames.User)
            .SingleOrDefaultAsync();

        if (role is null)
        {
            throw new InvalidOperationException("De standaardrol 'User' ontbreekt in dbo.Role.");
        }

        _dbContext.Users.Add(new User(
            role,
            name,
            email,
            passwordHash));

        await _dbContext.SaveChangesAsync();
    }
}
