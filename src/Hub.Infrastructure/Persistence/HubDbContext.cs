using Hub.Application.Common;
using Hub.Domain.Incidents;
using Hub.Domain.Services;
using Hub.Domain.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hub.Infrastructure.Persistence;

public class HubDbContext(DbContextOptions<HubDbContext> options)
    : IdentityUserContext<User, Guid>(options), IHubDbContext
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<IncidentService> IncidentServices => Set<IncidentService>();
    public DbSet<IncidentParticipant> IncidentParticipants => Set<IncidentParticipant>();
    public DbSet<TimelineEntry> TimelineEntries => Set<TimelineEntry>();
    public DbSet<StatusUpdate> StatusUpdates => Set<StatusUpdate>();
    public DbSet<ActionItem> ActionItems => Set<ActionItem>();
    public DbSet<Postmortem> Postmortems => Set<Postmortem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // Identity tables

        // Entity configurations are added per module via ApplyConfigurationsFromAssembly.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HubDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Convention (CLAUDE.md): enums are stored as strings.
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
    }
}
