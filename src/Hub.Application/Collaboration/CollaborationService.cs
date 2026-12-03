using Hub.Application.Common;

namespace Hub.Application.Collaboration;

/// <summary>
/// M3: participants, commander handoff, timeline, stakeholder updates. TODO: implement.
/// Invariant: exactly one active Commander; handoff is one atomic action (old Commander becomes Responder).
/// Timeline is append-only: no update/delete methods exist on purpose.
/// </summary>
public sealed class CollaborationService(IHubDbContext db, TimeProvider clock)
{
    public Task<IReadOnlyList<ParticipantDto>> ListParticipantsAsync(Guid incidentId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<ParticipantDto> AddParticipantAsync(Guid incidentId, AddParticipantRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task HandoffCommanderAsync(Guid incidentId, HandoffCommanderRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PagedResult<TimelineEntryDto>> ListTimelineAsync(Guid incidentId, int page, int pageSize, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<TimelineEntryDto> AddNoteAsync(Guid incidentId, AddNoteRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PagedResult<StatusUpdateDto>> ListUpdatesAsync(Guid incidentId, int page, int pageSize, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<StatusUpdateDto> PostUpdateAsync(Guid incidentId, PostUpdateRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
