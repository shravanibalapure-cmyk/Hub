using System.ComponentModel.DataAnnotations;
using Hub.Domain.Incidents;

namespace Hub.Application.Incidents;

public sealed record IncidentSummaryDto(
    Guid Id, string Number, string Title, Severity Severity, IncidentStatus Status, DateTime DeclaredAtUtc);

public sealed record IncidentDto(
    Guid Id, string Number, string Title, string? Summary, Severity Severity, IncidentStatus Status,
    DateTime DeclaredAtUtc, DateTime? ResolvedAtUtc, DateTime? ClosedAtUtc, int Version,
    IReadOnlyList<Guid> ServiceIds, IReadOnlyList<IncidentStatus> NextStatuses);

public sealed record DeclareIncidentRequest(
    [Required, MaxLength(200)] string Title, [MaxLength(2000)] string? Summary,
    Severity Severity, [Required, MinLength(1)] IReadOnlyList<Guid> ServiceIds);

/// <summary>Every change carries the Version the client saw; a mismatch returns 409.</summary>
public sealed record ChangeStatusRequest(IncidentStatus Status, int Version, [MaxLength(1000)] string? Note);

public sealed record ChangeSeverityRequest(Severity Severity, int Version, [MaxLength(1000)] string? Note);

public sealed record IncidentFilter(IncidentStatus? Status, Severity? Severity, Guid? ServiceId, string? Search);
