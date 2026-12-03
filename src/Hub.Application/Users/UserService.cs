using Hub.Application.Auth;
using Hub.Application.Common;
using Hub.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Hub.Application.Users;

public sealed class UserService(UserManager<User> users, AuthService auth, TimeProvider clock)
{
    public const int MaxPageSize = 100;

    public async Task<PagedResult<UserDto>> ListAsync(int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = users.Users.AsNoTracking();
        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(u => u.DisplayName).ThenBy(u => u.Email)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<UserDto>(items.Select(UserDto.From).ToList(), page, pageSize, total);
    }

    public async Task<UserDto> GetAsync(Guid id)
    {
        var user = await users.FindByIdAsync(id.ToString())
            ?? throw new AppException(ErrorKind.NotFound, "User not found.");
        return UserDto.From(user);
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            DisplayName = request.DisplayName.Trim(),
            GlobalRole = request.GlobalRole,
            IsActive = true,
            CreatedAtUtc = clock.GetUtcNow().UtcDateTime,
        };

        var result = await users.CreateAsync(user, request.Password);
        if (!result.Succeeded) throw ToException(result);
        return UserDto.From(user);
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, Guid actingUserId)
    {
        var user = await users.FindByIdAsync(id.ToString())
            ?? throw new AppException(ErrorKind.NotFound, "User not found.");

        // Guard rail: an admin cannot lock themselves out (keeps at least one admin).
        if (id == actingUserId &&
            (request.IsActive == false || (request.GlobalRole is { } r && r != GlobalRole.Admin)))
            throw new AppException(ErrorKind.Conflict, "You cannot deactivate or demote your own account.");

        if (request.DisplayName is { } name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new AppException(ErrorKind.Validation, "Display name cannot be empty.");
            user.DisplayName = name.Trim();
        }
        if (request.GlobalRole is { } role) user.GlobalRole = role;
        if (request.IsActive is { } active) user.IsActive = active;

        var result = await users.UpdateAsync(user);
        if (!result.Succeeded) throw ToException(result);

        // Deactivation or a role change ends existing sessions.
        if (request.IsActive == false || request.GlobalRole is not null)
            await auth.RevokeAllAsync(id);

        return UserDto.From(user);
    }

    private static AppException ToException(IdentityResult result)
    {
        var duplicate = result.Errors.Any(e => e.Code is "DuplicateEmail" or "DuplicateUserName");
        if (duplicate)
            return new AppException(ErrorKind.Conflict, "A user with this email already exists.");

        var errors = result.Errors
            .GroupBy(e => e.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "user")
            .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());
        return new AppException(ErrorKind.Validation, "One or more validation errors occurred.", errors);
    }
}
