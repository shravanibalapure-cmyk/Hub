using Hub.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Hub.Infrastructure.Persistence;

/// <summary>
/// Creates the first admin from configuration (<c>Seed:AdminEmail</c> / <c>Seed:AdminPassword</c>, supplied through
/// user-secrets or environment variables). Does nothing once an admin exists. No credentials live in the repo.
/// </summary>
public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var config = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(AdminSeeder));
        var users = services.GetRequiredService<UserManager<User>>();

        if (await users.Users.AnyAsync(u => u.GlobalRole == GlobalRole.Admin, ct)) return;

        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("No admin exists and Seed:AdminEmail / Seed:AdminPassword are not configured; nobody can sign in.");
            return;
        }

        var admin = new User
        {
            Id = Guid.NewGuid(),
            UserName = email.Trim(),
            Email = email.Trim(),
            DisplayName = config["Seed:AdminDisplayName"] is { Length: > 0 } n ? n : "Administrator",
            GlobalRole = GlobalRole.Admin,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
        };

        var result = await users.CreateAsync(admin, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                "Could not seed the first admin: " + string.Join("; ", result.Errors.Select(e => e.Description)));

        logger.LogInformation("Seeded first admin {Email}", admin.Email);
    }
}
