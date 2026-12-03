namespace Hub.Domain.Incidents;

/// <summary>Public stakeholder update. Internal notes are TimelineEntry(Type = Note), kept separate.</summary>
public class StatusUpdate
{
    public Guid Id { get; set; }
    public Guid IncidentId { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid AuthorUserId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
