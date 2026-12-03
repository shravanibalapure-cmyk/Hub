using Hub.Application;
using Hub.Application.Auth;
using Hub.Domain.Users;
using Hub.Infrastructure;
using Hub.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Hub.Application.Tests;

/// <summary>Controllable clock for expiry tests.</summary>
public sealed class TestClock : TimeProvider
{
    private DateTimeOffset _now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _now;
    public void Advance(TimeSpan by) => _now += by;
}

public sealed class FakeTokenService : ITokenService
{
    public (string Token, DateTime ExpiresAtUtc) CreateAccessToken(User user) =>
        ($"access-{user.Id}", DateTime.UtcNow.AddMinutes(15));
}

/// <summary>
/// Real services over a private in-memory SQLite database (one per test, never shared).
/// Uses the same Identity/EF registration as production.
/// </summary>
public sealed class TestApp : IAsyncDisposable
{
    private readonly SqliteConnection _keepAlive;
    public ServiceProvider Root { get; }
    public TestClock Clock { get; } = new();

    public TestApp(Dictionary<string, string?>? extraConfig = null)
    {
        var name = $"hubtest-{Guid.NewGuid():N}";
        var cs = $"Data Source={name};Mode=Memory;Cache=Shared";
        _keepAlive = new SqliteConnection(cs); // keeps the shared in-memory database alive
        _keepAlive.Open();

        var settings = new Dictionary<string, string?> { ["ConnectionStrings:Hub"] = cs };
        foreach (var kv in extraConfig ?? []) settings[kv.Key] = kv.Value;
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(config);
        services.AddInfrastructure(config);
        services.AddApplication();
        services.AddSingleton<TimeProvider>(Clock); // replaces the system clock
        services.AddSingleton<ITokenService, FakeTokenService>();
        services.AddSingleton<IOptions<AuthOptions>>(Options.Create(new AuthOptions { RefreshTokenDays = 7 }));
        Root = services.BuildServiceProvider();

        using var scope = Root.CreateScope();
        scope.ServiceProvider.GetRequiredService<HubDbContext>().Database.Migrate();
    }

    public AsyncServiceScope Scope() => Root.CreateAsyncScope();

    public async Task<User> AddUserAsync(
        string email = "user@example.com", string password = "correct-horse-battery",
        GlobalRole role = GlobalRole.Member, bool active = true)
    {
        await using var scope = Scope();
        var users = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<User>>();
        var user = new User
        {
            Id = Guid.NewGuid(), UserName = email, Email = email, DisplayName = email.Split('@')[0],
            GlobalRole = role, IsActive = active, CreatedAtUtc = Clock.GetUtcNow().UtcDateTime,
        };
        var result = await users.CreateAsync(user, password);
        Assert.True(result.Succeeded, string.Join(";", result.Errors.Select(e => e.Description)));
        return user;
    }

    public const string DummyPassword = "dummy-password-123";

    /// <summary>Two throwaway users (an active Member and a Viewer), in memory only.</summary>
    public async Task<(User Alice, User Bob)> AddDummyUsersAsync() =>
        (await AddUserAsync("alice@example.com", DummyPassword, GlobalRole.Member),
         await AddUserAsync("bob@example.com", DummyPassword, GlobalRole.Viewer));

    public async ValueTask DisposeAsync()
    {
        await Root.DisposeAsync();
        await _keepAlive.DisposeAsync();
    }
}
