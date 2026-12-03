namespace Hub.Domain.Incidents;

public class IncidentParticipant
{
    public Guid Id { get; set; }
    public Guid IncidentId { get; set; }
    public Guid UserId { get; set; }
    public ParticipantRole Role { get; set; }
    public DateTime JoinedAtUtc { get; set; }
    /// <summary>Set on handoff/removal. Rows are kept for history.</summary>
    public DateTime? LeftAtUtc { get; set; }
}
