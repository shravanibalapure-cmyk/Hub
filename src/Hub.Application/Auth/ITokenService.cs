using Hub.Domain.Users;

namespace Hub.Application.Auth;

/// <summary>Issues signed access tokens. Implemented in the API layer (JWT).</summary>
public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateAccessToken(User user);
}

public sealed class AuthOptions
{
    public const string Section = "Jwt";
    public string Issuer { get; set; } = "Hub";
    public string Audience { get; set; } = "Hub";
    public string SigningKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 7;
}
