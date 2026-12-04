using BusinessLayer.DTOs;

namespace BusinessLayer.Interfaces;

public interface IAccountService
{
    Task<AuthenticatedAccount?> AuthenticateAsync(string email, string password);

    /// <summary>Returns null when the email address is already registered.</summary>
    Task<AuthenticatedAccount?> RegisterAsync(
        string name,
        string email,
        string password);
}
