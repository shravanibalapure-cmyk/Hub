using Hub.Api.Auth;
using Hub.Application.Collaboration;
using Hub.Application.Common;
using Hub.Application.FollowThrough;
using Hub.Application.Incidents;
using Hub.Domain.Incidents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hub.Api.Controllers;

/// <summary>Incident core (M2) plus its sub-resources (M3 collaboration, M4 follow-through).</summary>
[ApiController]
[Route("api/v1/incidents")]
public sealed class IncidentsController(
    IncidentsService incidents, CollaborationService collaboration, FollowThroughService followThrough) : ControllerBase
{
    private Guid Me => User.UserId()!.Value;

    // ---- M2: core ----

    [HttpGet]
    public async Task<ActionResult<PagedResult<IncidentSummaryDto>>> List(
        [FromQuery] IncidentStatus? status, [FromQuery] Severity? severity, [FromQuery] Guid? serviceId,
        [FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default) =>
        await incidents.ListAsync(new IncidentFilter(status, severity, serviceId, search), page, pageSize, ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<IncidentDto>> Get(Guid id, CancellationToken ct) => await incidents.GetAsync(id, ct);

    [HttpPost]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<IncidentDto>> Declare(DeclareIncidentRequest request, CancellationToken ct)
    {
        var created = await incidents.DeclareAsync(request, Me, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPost("{id:guid}/status")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<IncidentDto>> ChangeStatus(Guid id, ChangeStatusRequest request, CancellationToken ct) =>
        await incidents.ChangeStatusAsync(id, request, Me, ct);

    [HttpPost("{id:guid}/severity")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<IncidentDto>> ChangeSeverity(Guid id, ChangeSeverityRequest request, CancellationToken ct) =>
        await incidents.ChangeSeverityAsync(id, request, Me, ct);

    // ---- M3: collaboration ----

    [HttpGet("{id:guid}/participants")]
    public async Task<ActionResult<IReadOnlyList<ParticipantDto>>> Participants(Guid id, CancellationToken ct) =>
        Ok(await collaboration.ListParticipantsAsync(id, ct));

    [HttpPost("{id:guid}/participants")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<ParticipantDto>> AddParticipant(Guid id, AddParticipantRequest request, CancellationToken ct) =>
        await collaboration.AddParticipantAsync(id, request, Me, ct);

    [HttpPost("{id:guid}/handoff")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<IActionResult> Handoff(Guid id, HandoffCommanderRequest request, CancellationToken ct)
    {
        await collaboration.HandoffCommanderAsync(id, request, Me, ct);
        return NoContent();
    }

    [HttpGet("{id:guid}/timeline")]
    public async Task<ActionResult<PagedResult<TimelineEntryDto>>> Timeline(
        Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default) =>
        await collaboration.ListTimelineAsync(id, page, pageSize, ct);

    [HttpPost("{id:guid}/notes")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<TimelineEntryDto>> AddNote(Guid id, AddNoteRequest request, CancellationToken ct) =>
        await collaboration.AddNoteAsync(id, request, Me, ct);

    [HttpGet("{id:guid}/updates")]
    public async Task<ActionResult<PagedResult<StatusUpdateDto>>> Updates(
        Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 25, CancellationToken ct = default) =>
        await collaboration.ListUpdatesAsync(id, page, pageSize, ct);

    [HttpPost("{id:guid}/updates")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<StatusUpdateDto>> PostUpdate(Guid id, PostUpdateRequest request, CancellationToken ct) =>
        await collaboration.PostUpdateAsync(id, request, Me, ct);

    // ---- M4: follow-through ----

    [HttpGet("{id:guid}/action-items")]
    public async Task<ActionResult<IReadOnlyList<ActionItemDto>>> ActionItems(Guid id, CancellationToken ct) =>
        Ok(await followThrough.ListActionItemsAsync(id, ct));

    [HttpPost("{id:guid}/action-items")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<ActionItemDto>> CreateActionItem(Guid id, CreateActionItemRequest request, CancellationToken ct) =>
        await followThrough.CreateActionItemAsync(id, request, Me, ct);

    [HttpPatch("{id:guid}/action-items/{itemId:guid}")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<ActionItemDto>> UpdateActionItem(
        Guid id, Guid itemId, UpdateActionItemRequest request, CancellationToken ct) =>
        await followThrough.UpdateActionItemAsync(id, itemId, request, Me, ct);

    [HttpGet("{id:guid}/postmortem")]
    public async Task<ActionResult<PostmortemDto>> Postmortem(Guid id, CancellationToken ct) =>
        await followThrough.GetPostmortemAsync(id, ct) is { } pm ? pm : NotFound();

    [HttpPut("{id:guid}/postmortem")]
    [Authorize(Policy = Policies.CanWrite)]
    public async Task<ActionResult<PostmortemDto>> SavePostmortem(Guid id, SavePostmortemRequest request, CancellationToken ct) =>
        await followThrough.SavePostmortemAsync(id, request, Me, ct);
}
