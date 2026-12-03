using Hub.Application.Common;

namespace Hub.Application.Services;

/// <summary>M2: service catalog. TODO: implement; deactivate instead of delete.</summary>
public sealed class ServiceCatalogService(IHubDbContext db, TimeProvider clock)
{
    public Task<PagedResult<ServiceDto>> ListAsync(bool includeInactive, int page, int pageSize, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<ServiceDto> GetAsync(Guid id, CancellationToken ct = default) => throw new NotImplementedException();

    public Task<ServiceDto> CreateAsync(CreateServiceRequest request, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<ServiceDto> UpdateAsync(Guid id, UpdateServiceRequest request, CancellationToken ct = default) =>
        throw new NotImplementedException();
}
