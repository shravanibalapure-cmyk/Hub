using Hub.Application.Insights;
using Microsoft.AspNetCore.Mvc;

namespace Hub.Api.Controllers;

[ApiController]
[Route("api/v1/dashboard")]
public sealed class DashboardController(InsightsService insights) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get(CancellationToken ct) => await insights.GetDashboardAsync(ct);
}
