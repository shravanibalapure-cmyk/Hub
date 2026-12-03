using Hub.Application.Common;
using Hub.Domain.Incidents;

namespace Hub.Application.Insights;

public sealed record DashboardDto(
    int OpenIncidents, IReadOnlyDictionary<Severity, int> OpenBySeverity, double? MttrMinutesLast30Days, int OverdueActionItems);

/// <summary>M5: dashboard and metrics. TODO: implement. MTTR = ResolvedAtUtc - DeclaredAtUtc, UTC throughout.</summary>
public sealed class InsightsService(IHubDbContext db, TimeProvider clock)
{
    public Task<DashboardDto> GetDashboardAsync(CancellationToken ct = default) => throw new NotImplementedException();
}
