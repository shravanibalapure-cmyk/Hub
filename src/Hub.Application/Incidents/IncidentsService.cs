using Hub.Application.Common;

namespace Hub.Application.Incidents;

/// <summary>
/// M2: incident core. TODO: implement. Rules to honour: transitions via IncidentWorkflow only; every
/// status/severity change appends a TimelineEntry and bumps Version in one transaction; a stale
/// Version throws AppException(Conflict); the declaring user becomes the Commander.
/// </summary>
public sealed class IncidentsService(IHubDbContext db, TimeProvider clock)
{
    public Task<PagedResult<IncidentSummaryDto>> ListAsync(IncidentFilter filter, int page, int pageSize, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<IncidentDto> GetAsync(Guid id, CancellationToken ct = default) => throw new NotImplementedException();

    public Task<IncidentDto> DeclareAsync(DeclareIncidentRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<IncidentDto> ChangeStatusAsync(Guid id, ChangeStatusRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<IncidentDto> ChangeSeverityAsync(Guid id, ChangeSeverityRequest request, Guid actingUserId, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
