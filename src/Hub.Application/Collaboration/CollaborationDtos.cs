using System.ComponentModel.DataAnnotations;
using Hub.Domain.Incidents;

namespace Hub.Application.Collaboration;

public sealed record ParticipantDto(Guid Id, Guid UserId, ParticipantRole Role, DateTime JoinedAtUtc, DateTime? LeftAtUtc);
public sealed record AddParticipantRequest(Guid UserId, ParticipantRole Role);
public sealed record HandoffCommanderRequest(Guid NewCommanderUserId, int Version);

public sealed record TimelineEntryDto(Guid Id, TimelineEntryType Type, string Message, Guid? ActorUserId, DateTime CreatedAtUtc);
public sealed record AddNoteRequest([Required, MaxLength(2000)] string Message);

public sealed record StatusUpdateDto(Guid Id, string Message, Guid AuthorUserId, DateTime CreatedAtUtc);
public sealed record PostUpdateRequest([Required, MaxLength(2000)] string Message);
