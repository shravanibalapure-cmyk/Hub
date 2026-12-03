using Hub.Domain.Incidents;
using Hub.Domain.Services;
using Hub.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Hub.Application.Common;

/// <summary>The slice of the database Application services need beyond UserManager.</summary>
public interface IHubDbContext
{
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<Service> Services { get; }
    DbSet<Incident> Incidents { get; }
    DbSet<IncidentService> IncidentServices { get; }
    DbSet<IncidentParticipant> IncidentParticipants { get; }
    DbSet<TimelineEntry> TimelineEntries { get; }
    DbSet<StatusUpdate> StatusUpdates { get; }
    DbSet<ActionItem> ActionItems { get; }
    DbSet<Postmortem> Postmortems { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
