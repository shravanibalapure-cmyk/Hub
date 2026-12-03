using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Hub.Application.Auth;
using Hub.Domain.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Hub.Api.Auth;

public static class HubClaims
{
    public const string Name = "name";
    public const string Role = "role";

    public static Guid? UserId(this ClaimsPrincipal p) =>
        Guid.TryParse(p.FindFirstValue("sub"), out var id) ? id : null;
}

public static class Policies
{
    /// <summary>Admin only (user management).</summary>
    public const string Admin = "Admin";

    /// <summary>Admin or Member: may change incident data. Viewers are read-only. Used from M2 onward.</summary>
    public const string CanWrite = "CanWrite";
}

public static class AuthSetup
{
    private const int MinKeyBytes = 32;

    public static IServiceCollection AddHubAuth(this IServiceCollection services, IConfiguration config, IHostEnvironment env)
    {
        var opts = config.GetSection(AuthOptions.Section).Get<AuthOptions>() ?? new AuthOptions();

        if (string.IsNullOrWhiteSpace(opts.SigningKey))
        {
            // The key is a secret: never in the repo. Development gets a throwaway key (tokens die on restart).
            if (!env.IsDevelopment())
                throw new InvalidOperationException("Jwt:SigningKey must be configured (user-secrets or environment variable).");
            opts.SigningKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(MinKeyBytes));
        }
        if (Encoding.UTF8.GetByteCount(opts.SigningKey) < MinKeyBytes)
            throw new InvalidOperationException($"Jwt:SigningKey must be at least {MinKeyBytes} bytes.");

        services.AddSingleton<Microsoft.Extensions.Options.IOptions<AuthOptions>>(
            Microsoft.Extensions.Options.Options.Create(opts));
        services.AddScoped<ITokenService, JwtTokenService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(o =>
            {
                o.MapInboundClaims = false;
                o.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = opts.Issuer,
                    ValidateAudience = true,
                    ValidAudience = opts.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opts.SigningKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = HubClaims.Name,
                    RoleClaimType = HubClaims.Role,
                };
                o.Events = new JwtBearerEvents { OnTokenValidated = RejectInactiveOrChangedUsers };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.Admin, p => p.RequireRole(nameof(GlobalRole.Admin)))
            .AddPolicy(Policies.CanWrite, p => p.RequireRole(nameof(GlobalRole.Admin), nameof(GlobalRole.Member)));

        return services;
    }

    /// <summary>
    /// A valid token is not enough: the account must still be active and keep the role in the token, so
    /// deactivation and role changes take effect immediately instead of when the token expires.
    /// </summary>
    private static async Task RejectInactiveOrChangedUsers(TokenValidatedContext ctx)
    {
        var id = ctx.Principal?.UserId();
        var user = id is null
            ? null
            : await ctx.HttpContext.RequestServices.GetRequiredService<UserManager<User>>().FindByIdAsync(id.Value.ToString());

        if (user is null || !user.IsActive ||
            ctx.Principal!.FindFirstValue(HubClaims.Role) != user.GlobalRole.ToString())
            ctx.Fail("Account is inactive or its role changed.");
    }
}
