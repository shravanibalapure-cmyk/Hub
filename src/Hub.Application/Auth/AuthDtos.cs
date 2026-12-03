using System.ComponentModel.DataAnnotations;
using Hub.Domain.Users;

namespace Hub.Application.Auth;

public sealed record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public sealed record RefreshRequest([Required] string RefreshToken);

public sealed record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    UserDto User);

public sealed record UserDto(
    Guid Id,
    string Email,
    string DisplayName,
    GlobalRole GlobalRole,
    bool IsActive,
    DateTime CreatedAtUtc)
{
    public static UserDto From(User u) =>
        new(u.Id, u.Email ?? string.Empty, u.DisplayName, u.GlobalRole, u.IsActive, u.CreatedAtUtc);
}
