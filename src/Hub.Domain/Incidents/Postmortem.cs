namespace Hub.Domain.Incidents;

/// <summary>1:1 with Incident. Open decision #3: SEV1/SEV2 must have a published postmortem to close (default).</summary>
public class Postmortem
{
    public Guid IncidentId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string RootCause { get; set; } = string.Empty;
    public string Impact { get; set; } = string.Empty;
    public string LessonsLearned { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
