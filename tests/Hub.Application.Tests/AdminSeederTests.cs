using Hub.Domain.Users;
using Hub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hub.Application.Tests;

public sealed class AdminSeederTests
{
    private static Dictionary<string, string?> Seed(string email = "root@example.com", string password = "a-long-seed-password") =>
        new() { ["Seed:AdminEmail"] = email, ["Seed:AdminPassword"] = password };

    [Fact]
    public async Task Seeds_FirstAdminFromConfiguration()
    {
        await using var app = new TestApp(Seed());
        await using var scope = app.Scope();

        await AdminSeeder.SeedAsync(scope.ServiceProvider);

        var admin = await scope.ServiceProvider.GetRequiredService<UserManager<User>>().FindByEmailAsync("root@example.com");
        Assert.NotNull(admin);
        Assert.Equal(GlobalRole.Admin, admin.GlobalRole);
        Assert.True(admin.IsActive);
    }

    [Fact]
    public async Task Seeding_IsIdempotent()
    {
        await using var app = new TestApp(Seed());
        await using var scope = app.Scope();

        await AdminSeeder.SeedAsync(scope.ServiceProvider);
        await AdminSeeder.SeedAsync(scope.ServiceProvider);

        Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<HubDbContext>().Users.CountAsync());
    }

    [Fact]
    public async Task Seeding_WithoutConfiguration_CreatesNobody()
    {
        await using var app = new TestApp();
        await using var scope = app.Scope();

        await AdminSeeder.SeedAsync(scope.ServiceProvider);

        Assert.Equal(0, await scope.ServiceProvider.GetRequiredService<HubDbContext>().Users.CountAsync());
    }

    [Fact]
    public async Task Seeding_SkippedWhenAnAdminAlreadyExists()
    {
        await using var app = new TestApp(Seed());
        await app.AddUserAsync("existing@example.com", "correct-horse-battery", GlobalRole.Admin);
        await using var scope = app.Scope();

        await AdminSeeder.SeedAsync(scope.ServiceProvider);

        Assert.Null(await scope.ServiceProvider.GetRequiredService<UserManager<User>>().FindByEmailAsync("root@example.com"));
    }
}
