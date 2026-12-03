using Hub.Api.Auth;
using Hub.Application.Common;
using Hub.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hub.Api.Controllers;

[ApiController]
[Route("api/v1/services")]
public sealed class ServicesController(ServiceCatalogService services) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ServiceDto>>> List(
        [FromQuery] bool includeInactive = false, [FromQuery] int page = 1, [FromQuery] int pageSize = 25,
        CancellationToken ct = default) =>
        await services.ListAsync(includeInactive, page, pageSize, ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServiceDto>> Get(Guid id, CancellationToken ct) => await services.GetAsync(id, ct);

    [HttpPost]
    [Authorize(Policy = Policies.Admin)]
    public async Task<ActionResult<ServiceDto>> Create(CreateServiceRequest request, CancellationToken ct)
    {
        var created = await services.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPatch("{id:guid}")]
    [Authorize(Policy = Policies.Admin)]
    public async Task<ActionResult<ServiceDto>> Update(Guid id, UpdateServiceRequest request, CancellationToken ct) =>
        await services.UpdateAsync(id, request, ct);
}
