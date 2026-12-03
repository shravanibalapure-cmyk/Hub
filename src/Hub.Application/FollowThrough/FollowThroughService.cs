using Hub.Application.Common;

namespace Hub.Application.FollowThrough;

/// <summary>
/// M4: action items, postmortem, close rules. TODO: implement. Close rule (open decision #3):
/// SEV1/SEV2 incidents cannot move Resolved to Closed without a published postmortem.
/// Item changes also write TimelineEntry(ActionItemChanged).
/// </summary>
public sealed class FollowThroughService(IHubDbContext db, TimeProvider clock)
{
    public Task<IReadOnlyList<ActionItemDto>> ListActionItemsAsync(Guid incidentId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<ActionItemDto> CreateActionItemAsync(Guid incidentId, CreateActionItemRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<ActionItemDto> UpdateActionItemAsync(Guid incidentId, Guid itemId, UpdateActionItemRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PostmortemDto?> GetPostmortemAsync(Guid incidentId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PostmortemDto> SavePostmortemAsync(Guid incidentId, SavePostmortemRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
