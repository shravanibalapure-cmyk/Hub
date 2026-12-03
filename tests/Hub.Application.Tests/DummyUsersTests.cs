using Hub.Application.Auth;
using Hub.Application.Users;
using Hub.Domain.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Hub.Application.Tests;

public sealed class DummyUsersTests
{
    [Fact]
    public async Task DummyUsers_AreCreatedInMemoryAndCanSignIn()
    {
        await using var app = new TestApp();

        var (alice, bob) = await app.AddDummyUsersAsync();

        await using var scope = app.Scope();
        var list = await scope.ServiceProvider.GetRequiredService<UserService>().ListAsync(1, 10);
        Assert.Equal(2, list.TotalCount);
        Assert.Equal(GlobalRole.Member, alice.GlobalRole);
        Assert.Equal(GlobalRole.Viewer, bob.GlobalRole);

        var login = await scope.ServiceProvider.GetRequiredService<AuthService>()
            .LoginAsync(new LoginRequest("alice@example.com", TestApp.DummyPassword));
        Assert.Equal(alice.Id, login.User.Id);
    }
}
