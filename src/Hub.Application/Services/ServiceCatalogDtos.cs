using System.ComponentModel.DataAnnotations;
using Hub.Domain.Services;

namespace Hub.Application.Services;

public sealed record ServiceDto(Guid Id, string Name, string? Description, Guid? OwnerUserId, bool IsActive)
{
    public static ServiceDto From(Service s) => new(s.Id, s.Name, s.Description, s.OwnerUserId, s.IsActive);
}

public sealed record CreateServiceRequest(
    [Required, MaxLength(100)] string Name, [MaxLength(500)] string? Description, Guid? OwnerUserId);

/// <summary>Partial update: null means "leave unchanged".</summary>
public sealed record UpdateServiceRequest(
    [MaxLength(100)] string? Name, [MaxLength(500)] string? Description, Guid? OwnerUserId, bool? IsActive);
