using System.ComponentModel.DataAnnotations;
using Hub.Domain.Incidents;

namespace Hub.Application.FollowThrough;

public sealed record ActionItemDto(
    Guid Id, string Title, Guid? AssigneeUserId, DateTime? DueAtUtc, ActionItemStatus Status, DateTime? CompletedAtUtc);
public sealed record CreateActionItemRequest([Required, MaxLength(300)] string Title, Guid? AssigneeUserId, DateTime? DueAtUtc);
public sealed record UpdateActionItemRequest([MaxLength(300)] string? Title, Guid? AssigneeUserId, DateTime? DueAtUtc, ActionItemStatus? Status);

public sealed record PostmortemDto(
    Guid IncidentId, string Summary, string RootCause, string Impact, string LessonsLearned, bool IsPublished, DateTime UpdatedAtUtc);
public sealed record SavePostmortemRequest(
    [MaxLength(4000)] string Summary, [MaxLength(4000)] string RootCause,
    [MaxLength(4000)] string Impact, [MaxLength(4000)] string LessonsLearned, bool Publish);
