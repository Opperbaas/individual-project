namespace BusinessLayer.DTOs;

public sealed record AuthenticatedAccount(
    int UserId,
    string Name,
    string Email,
    string? RoleName);
