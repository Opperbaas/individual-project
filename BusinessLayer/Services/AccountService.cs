using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using DataAccesLayer.DTOs;
using DataAccesLayer.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace BusinessLayer.Services;

public sealed class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;
    // ASP.NET Core Identity gebruikt dit om wachtwoordhashes te maken en te controleren; het hoort niet bij EF Core.
    private readonly IPasswordHasher<AccountUserRecord> _passwordHasher;

    public AccountService(
        IAccountRepository accountRepository,
        IPasswordHasher<AccountUserRecord> passwordHasher)
    {
        _accountRepository = accountRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthenticatedAccount?> AuthenticateAsync(
        string email,
        string password)
    {
        var account = await _accountRepository.FindByEmailAsync(email);
        if (account is null ||
            _passwordHasher.VerifyHashedPassword(
                account,
                account.PasswordHash,
                password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return ToAuthenticatedAccount(account);
    }

    public async Task<AuthenticatedAccount?> RegisterAsync(
        string name,
        string email,
        string password)
    {
        if (await _accountRepository.EmailExistsAsync(email))
        {
            return null;
        }

        var account = new AccountUserRecord
        {
            Name = name,
            Email = email
        };
        var passwordHash = _passwordHasher.HashPassword(account, password);

        await _accountRepository.CreateAsync(name, email, passwordHash);

        var createdAccount = await _accountRepository.FindByEmailAsync(email)
            ?? throw new InvalidOperationException(
                "Het account is aangemaakt, maar kon daarna niet worden opgehaald.");

        return ToAuthenticatedAccount(createdAccount);
    }

    private static AuthenticatedAccount ToAuthenticatedAccount(AccountUserRecord account)
    {
        return new AuthenticatedAccount(
            account.UserId,
            account.Name,
            account.Email,
            account.RoleName);
    }
}
