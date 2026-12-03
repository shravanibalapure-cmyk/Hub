using Hub.Application.Auth;
using Hub.Application.Common;
using Hub.Application.Users;
using Hub.Domain.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Hub.Application.Tests;

public sealed class AuthServiceTests
{
    private const string Password = "correct-horse-battery";

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokensAndUser()
    {
        await using var app = new TestApp();
        await app.AddUserAsync("ada@example.com", Password, GlobalRole.Member);
        await using var scope = app.Scope();

        var result = await scope.ServiceProvider.GetRequiredService<AuthService>()
            .LoginAsync(new LoginRequest("ADA@example.com", Password)); // email lookup is case-insensitive

        Assert.False(string.IsNullOrEmpty(result.AccessToken));
        Assert.False(string.IsNullOrEmpty(result.RefreshToken));
        Assert.Equal("ada@example.com", result.User.Email);
        Assert.Equal(GlobalRole.Member, result.User.GlobalRole);
    }

    [Theory]
    [InlineData("ada@example.com", "wrong-password-here")]
    [InlineData("nobody@example.com", Password)]
    public async Task Login_WithBadCredentials_IsUnauthorizedWithSameMessage(string email, string password)
    {
        await using var app = new TestApp();
        await app.AddUserAsync("ada@example.com", Password);
        await using var scope = app.Scope();

        var ex = await Assert.ThrowsAsync<AppException>(() => scope.ServiceProvider
            .GetRequiredService<AuthService>().LoginAsync(new LoginRequest(email, password)));

        Assert.Equal(ErrorKind.Unauthorized, ex.Kind);
        Assert.Equal("Invalid email or password.", ex.Message);
    }

    [Fact]
    public async Task Login_AsDeactivatedUser_IsRejectedEvenWithCorrectPassword()
    {
        await using var app = new TestApp();
        await app.AddUserAsync("gone@example.com", Password, active: false);
        await using var scope = app.Scope();

        var ex = await Assert.ThrowsAsync<AppException>(() => scope.ServiceProvider
            .GetRequiredService<AuthService>().LoginAsync(new LoginRequest("gone@example.com", Password)));

        Assert.Equal(ErrorKind.Unauthorized, ex.Kind);
    }

    [Fact]
    public async Task Refresh_RotatesTokenAndRejectsReuse()
    {
        await using var app = new TestApp();
        await app.AddUserAsync("ada@example.com", Password);

        string first;
        await using (var s = app.Scope())
            first = (await s.ServiceProvider.GetRequiredService<AuthService>()
                .LoginAsync(new LoginRequest("ada@example.com", Password))).RefreshToken;

        string second;
        await using (var s = app.Scope())
            second = (await s.ServiceProvider.GetRequiredService<AuthService>()
                .RefreshAsync(new RefreshRequest(first))).RefreshToken;
        Assert.NotEqual(first, second);

        await using (var s = app.Scope())
        {
            var ex = await Assert.ThrowsAsync<AppException>(() => s.ServiceProvider
                .GetRequiredService<AuthService>().RefreshAsync(new RefreshRequest(first)));
            Assert.Equal(ErrorKind.Unauthorized, ex.Kind);
        }
    }

    [Fact]
    public async Task Refresh_AfterExpiry_IsRejected()
    {
        await using var app = new TestApp();
        await app.AddUserAsync("ada@example.com", Password);
        string token;
        await using (var s = app.Scope())
            token = (await s.ServiceProvider.GetRequiredService<AuthService>()
                .LoginAsync(new LoginRequest("ada@example.com", Password))).RefreshToken;

        app.Clock.Advance(TimeSpan.FromDays(8));

        await using var scope = app.Scope();
        var ex = await Assert.ThrowsAsync<AppException>(() => scope.ServiceProvider
            .GetRequiredService<AuthService>().RefreshAsync(new RefreshRequest(token)));
        Assert.Equal(ErrorKind.Unauthorized, ex.Kind);
    }

    [Fact]
    public async Task Refresh_StoresOnlyAHashOfTheToken()
    {
        await using var app = new TestApp();
        await app.AddUserAsync("ada@example.com", Password);
        await using var scope = app.Scope();
        var token = (await scope.ServiceProvider.GetRequiredService<AuthService>()
            .LoginAsync(new LoginRequest("ada@example.com", Password))).RefreshToken;

        var db = scope.ServiceProvider.GetRequiredService<Hub.Infrastructure.Persistence.HubDbContext>();
        var stored = Assert.Single(db.RefreshTokens.ToList());
        Assert.NotEqual(token, stored.TokenHash);
        Assert.DoesNotContain(token, stored.TokenHash);
    }

    [Fact]
    public async Task Deactivation_RevokesRefreshTokens()
    {
        await using var app = new TestApp();
        var admin = await app.AddUserAsync("admin@example.com", Password, GlobalRole.Admin);
        var member = await app.AddUserAsync("ada@example.com", Password);
        string token;
        await using (var s = app.Scope())
            token = (await s.ServiceProvider.GetRequiredService<AuthService>()
                .LoginAsync(new LoginRequest("ada@example.com", Password))).RefreshToken;

        await using (var s = app.Scope())
            await s.ServiceProvider.GetRequiredService<UserService>()
                .UpdateAsync(member.Id, new UpdateUserRequest(null, null, false), admin.Id);

        await using var scope = app.Scope();
        var ex = await Assert.ThrowsAsync<AppException>(() => scope.ServiceProvider
            .GetRequiredService<AuthService>().RefreshAsync(new RefreshRequest(token)));
        Assert.Equal(ErrorKind.Unauthorized, ex.Kind);
    }
}
