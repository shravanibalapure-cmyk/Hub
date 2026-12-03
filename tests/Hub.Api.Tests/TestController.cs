using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hub.Api.Tests;

/// <summary>Test-only endpoint (picked up via AddApplicationPart in the factory).</summary>
[ApiController]
[AllowAnonymous]
[Route("__test")]
public sealed class TestController : ControllerBase
{
    [HttpGet("boom")]
    public IActionResult Boom() => throw new InvalidOperationException("secret internal detail");
}
