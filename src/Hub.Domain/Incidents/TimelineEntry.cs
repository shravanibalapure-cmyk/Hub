namespace Hub.Domain.Incidents;

public enum TimelineEntryType { Declared, StatusChanged, SeverityChanged, RoleChanged, Note, UpdatePosted, ActionItemChanged }

/// <summary>Append-only. Never update or delete.</summary>
public class TimelineEntry
{
    public Guid Id { get; set; }
    public Guid IncidentId { get; set; }
    public TimelineEntryType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid? ActorUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
