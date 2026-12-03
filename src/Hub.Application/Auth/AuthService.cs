using System.Security.Cryptography;
using System.Text;
using Hub.Application.Common;
using Hub.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Hub.Application.Auth;

public sealed class AuthService(
    UserManager<User> users,
    IHubDbContext db,
    ITokenService tokens,
    IOptions<AuthOptions> options,
    TimeProvider clock)
{
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await users.FindByEmailAsync(request.Email);
        // Same response for unknown email, wrong password and deactivated account (no account enumeration).
        if (user is null || !user.IsActive || !await users.CheckPasswordAsync(user, request.Password))
            throw new AppException(ErrorKind.Unauthorized, "Invalid email or password.");

        return await IssueAsync(user, ct);
    }

    public async Task<AuthResponse> RefreshAsync(RefreshRequest request, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var hash = Hash(request.RefreshToken);
        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.TokenHash == hash, ct);
        if (stored is null || !stored.IsActive(now))
            throw new AppException(ErrorKind.Unauthorized, "Invalid or expired refresh token.");

        var user = await users.FindByIdAsync(stored.UserId.ToString());
        if (user is null || !user.IsActive)
            throw new AppException(ErrorKind.Unauthorized, "Invalid or expired refresh token.");

        stored.RevokedAtUtc = now; // rotation: every refresh token is single-use
        return await IssueAsync(user, ct); // saves the revocation together with the new token
    }

    public async Task<UserDto> GetMeAsync(Guid userId)
    {
        var user = await users.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
            throw new AppException(ErrorKind.Unauthorized, "Account is not available.");
        return UserDto.From(user);
    }

    /// <summary>Revokes every outstanding refresh token of a user (deactivation, role change).</summary>
    public async Task RevokeAllAsync(Guid userId, CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var active = await db.RefreshTokens.Where(t => t.UserId == userId && t.RevokedAtUtc == null).ToListAsync(ct);
        foreach (var t in active) t.RevokedAtUtc = now;
        await db.SaveChangesAsync(ct);
    }

    private async Task<AuthResponse> IssueAsync(User user, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var (access, accessExpires) = tokens.CreateAccessToken(user);

        var refresh = Base64Url(RandomNumberGenerator.GetBytes(32));
        db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = Hash(refresh),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(options.Value.RefreshTokenDays),
        });
        await db.SaveChangesAsync(ct);

        return new AuthResponse(access, accessExpires, refresh, UserDto.From(user));
    }

    private static string Hash(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private static string Base64Url(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
