using Hub.Application.Common;
using Hub.Application.Users;
using Hub.Domain.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Hub.Application.Tests;

public sealed class UserServiceTests
{
    private const string Password = "correct-horse-battery";

    [Fact]
    public async Task Create_PersistsActiveUserWithRole()
    {
        await using var app = new TestApp();
        await using var scope = app.Scope();
        var svc = scope.ServiceProvider.GetRequiredService<UserService>();

        var created = await svc.CreateAsync(new CreateUserRequest("new@example.com", "New Person", Password, GlobalRole.Viewer));

        Assert.True(created.IsActive);
        Assert.Equal(GlobalRole.Viewer, created.GlobalRole);
        Assert.Equal("new@example.com", (await svc.GetAsync(created.Id)).Email);
    }

    [Fact]
    public async Task Create_WithDuplicateEmail_IsConflictRegardlessOfCase()
    {
        await using var app = new TestApp();
        await app.AddUserAsync("dup@example.com", Password);
        await using var scope = app.Scope();

        var ex = await Assert.ThrowsAsync<AppException>(() => scope.ServiceProvider.GetRequiredService<UserService>()
            .CreateAsync(new CreateUserRequest("DUP@example.com", "Dup", Password, GlobalRole.Member)));

        Assert.Equal(ErrorKind.Conflict, ex.Kind);
    }

    [Fact]
    public async Task Create_WithWeakPassword_IsValidationErrorOnPasswordField()
    {
        await using var app = new TestApp();
        await using var scope = app.Scope();

        var ex = await Assert.ThrowsAsync<AppException>(() => scope.ServiceProvider.GetRequiredService<UserService>()
            .CreateAsync(new CreateUserRequest("weak@example.com", "Weak", "short", GlobalRole.Member)));

        Assert.Equal(ErrorKind.Validation, ex.Kind);
        Assert.Contains("password", ex.Errors!.Keys);
    }

    [Fact]
    public async Task Update_ChangesRoleAndDeactivatesWithoutDeleting()
    {
        await using var app = new TestApp();
        var admin = await app.AddUserAsync("admin@example.com", Password, GlobalRole.Admin);
        var member = await app.AddUserAsync("ada@example.com", Password);
        await using var scope = app.Scope();
        var svc = scope.ServiceProvider.GetRequiredService<UserService>();

        var updated = await svc.UpdateAsync(member.Id, new UpdateUserRequest("Ada L.", GlobalRole.Viewer, false), admin.Id);

        Assert.Equal("Ada L.", updated.DisplayName);
        Assert.Equal(GlobalRole.Viewer, updated.GlobalRole);
        Assert.False(updated.IsActive);
        Assert.Equal(2, (await svc.ListAsync(1, 10)).TotalCount); // still listed: deactivated, not deleted
    }

    [Fact]
    public async Task Update_AdminCannotDeactivateOrDemoteSelf()
    {
        await using var app = new TestApp();
        var admin = await app.AddUserAsync("admin@example.com", Password, GlobalRole.Admin);
        await using var scope = app.Scope();
        var svc = scope.ServiceProvider.GetRequiredService<UserService>();

        var deactivate = await Assert.ThrowsAsync<AppException>(() =>
            svc.UpdateAsync(admin.Id, new UpdateUserRequest(null, null, false), admin.Id));
        var demote = await Assert.ThrowsAsync<AppException>(() =>
            svc.UpdateAsync(admin.Id, new UpdateUserRequest(null, GlobalRole.Member, null), admin.Id));

        Assert.Equal(ErrorKind.Conflict, deactivate.Kind);
        Assert.Equal(ErrorKind.Conflict, demote.Kind);
    }

    [Fact]
    public async Task Update_UnknownUser_IsNotFound()
    {
        await using var app = new TestApp();
        await using var scope = app.Scope();

        var ex = await Assert.ThrowsAsync<AppException>(() => scope.ServiceProvider.GetRequiredService<UserService>()
            .UpdateAsync(Guid.NewGuid(), new UpdateUserRequest("x", null, null), Guid.NewGuid()));

        Assert.Equal(ErrorKind.NotFound, ex.Kind);
    }

    [Fact]
    public async Task List_IsPagedAndClampsPageSize()
    {
        await using var app = new TestApp();
        for (var i = 0; i < 5; i++) await app.AddUserAsync($"user{i}@example.com", Password);
        await using var scope = app.Scope();
        var svc = scope.ServiceProvider.GetRequiredService<UserService>();

        var page2 = await svc.ListAsync(2, 2);
        Assert.Equal(5, page2.TotalCount);
        Assert.Equal(2, page2.Items.Count);
        Assert.Equal(2, page2.Page);

        var huge = await svc.ListAsync(0, 10_000);
        Assert.Equal(1, huge.Page);
        Assert.Equal(UserService.MaxPageSize, huge.PageSize);
    }
}
