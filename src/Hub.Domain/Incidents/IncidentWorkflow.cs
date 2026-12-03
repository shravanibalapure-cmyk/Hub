namespace Hub.Domain.Incidents;

/// <summary>The single home of the status workflow rules. Everything else asks this class.</summary>
public static class IncidentWorkflow
{
    private static readonly IReadOnlyDictionary<IncidentStatus, IncidentStatus[]> Allowed =
        new Dictionary<IncidentStatus, IncidentStatus[]>
        {
            [IncidentStatus.Declared] = [IncidentStatus.Investigating],
            [IncidentStatus.Investigating] = [IncidentStatus.Identified],
            [IncidentStatus.Identified] = [IncidentStatus.Mitigating],
            [IncidentStatus.Mitigating] = [IncidentStatus.Monitoring],
            [IncidentStatus.Monitoring] = [IncidentStatus.Resolved],
            [IncidentStatus.Resolved] = [IncidentStatus.Closed, IncidentStatus.Investigating], // reopen
            [IncidentStatus.Closed] = [],
        };

    public static bool CanTransition(IncidentStatus from, IncidentStatus to) =>
        Allowed.TryGetValue(from, out var next) && next.Contains(to);

    /// <summary>TODO(M2): decide whether a Closed incident may be reopened (currently not).</summary>
    public static IReadOnlyList<IncidentStatus> NextStatuses(IncidentStatus from) => Allowed[from];
}
