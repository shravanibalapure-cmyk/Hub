using System.ComponentModel.DataAnnotations;
using Hub.Domain.Users;

namespace Hub.Application.Users;

public sealed record CreateUserRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MaxLength(100)] string DisplayName,
    [Required] string Password,
    GlobalRole GlobalRole);

/// <summary>Partial update: null means "leave unchanged".</summary>
public sealed record UpdateUserRequest(
    [MaxLength(100)] string? DisplayName,
    GlobalRole? GlobalRole,
    bool? IsActive);
