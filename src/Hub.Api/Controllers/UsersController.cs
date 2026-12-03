using Hub.Api.Auth;
using Hub.Application.Auth;
using Hub.Application.Common;
using Hub.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hub.Api.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize(Policy = Policies.Admin)]
public sealed class UsersController(UserService users) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<UserDto>>> List(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default) =>
        await users.ListAsync(page, pageSize, ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDto>> Get(Guid id) => await users.GetAsync(id);

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create(CreateUserRequest request)
    {
        var created = await users.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPatch("{id:guid}")]
    public async Task<ActionResult<UserDto>> Update(Guid id, UpdateUserRequest request) =>
        await users.UpdateAsync(id, request, User.UserId()!.Value);
}
