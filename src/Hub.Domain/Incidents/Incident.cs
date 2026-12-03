using Hub.Domain.Services;

namespace Hub.Domain.Incidents;

public class Incident
{
    public Guid Id { get; set; }
    /// <summary>Human-friendly sequence, rendered as INC-0042.</summary>
    public int Number { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public Severity Severity { get; set; }
    public IncidentStatus Status { get; set; } = IncidentStatus.Declared;
    public Guid CreatedByUserId { get; set; }
    public DateTime DeclaredAtUtc { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public DateTime? ClosedAtUtc { get; set; }
    /// <summary>Optimistic concurrency token; bump on every change. Conflicts return 409.</summary>
    public int Version { get; set; }

    public List<IncidentService> Services { get; set; } = [];
    public List<IncidentParticipant> Participants { get; set; } = [];
    public List<TimelineEntry> Timeline { get; set; } = [];
    public List<StatusUpdate> Updates { get; set; } = [];
    public List<ActionItem> ActionItems { get; set; } = [];
    public Postmortem? Postmortem { get; set; }

    public string DisplayNumber => $"INC-{Number:0000}";
}

/// <summary>Join: incident ↔ affected service.</summary>
public class IncidentService
{
    public Guid IncidentId { get; set; }
    public Guid ServiceId { get; set; }
    public Service? Service { get; set; }
}
