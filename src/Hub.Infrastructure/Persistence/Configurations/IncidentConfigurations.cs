using Hub.Domain.Incidents;
using Hub.Domain.Services;
using Hub.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hub.Infrastructure.Persistence.Configurations;

public sealed class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> b)
    {
        b.ToTable("Services");
        b.HasKey(s => s.Id);
        b.Property(s => s.Name).HasMaxLength(100).IsRequired();
        b.Property(s => s.Description).HasMaxLength(500);
        b.HasIndex(s => s.Name).IsUnique();
        b.HasOne<User>().WithMany().HasForeignKey(s => s.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> b)
    {
        b.ToTable("Incidents");
        b.HasKey(i => i.Id);
        b.Ignore(i => i.DisplayNumber);
        b.Property(i => i.Number).ValueGeneratedNever(); // assigned by IncidentsService (max + 1, inside a transaction)
        b.HasIndex(i => i.Number).IsUnique();
        b.Property(i => i.Title).HasMaxLength(200).IsRequired();
        b.Property(i => i.Summary).HasMaxLength(2000);
        b.Property(i => i.Severity).HasMaxLength(10);
        b.Property(i => i.Status).HasMaxLength(20);
        b.Property(i => i.Version).IsConcurrencyToken(); // SQLite has no rowversion; the service bumps it
        b.HasIndex(i => i.Status);
        b.HasOne<User>().WithMany().HasForeignKey(i => i.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(i => i.Postmortem).WithOne().HasForeignKey<Postmortem>(p => p.IncidentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class IncidentServiceConfiguration : IEntityTypeConfiguration<IncidentService>
{
    public void Configure(EntityTypeBuilder<IncidentService> b)
    {
        b.ToTable("IncidentServices");
        b.HasKey(x => new { x.IncidentId, x.ServiceId });
        b.HasOne<Incident>().WithMany(i => i.Services).HasForeignKey(x => x.IncidentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Service).WithMany().HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class IncidentParticipantConfiguration : IEntityTypeConfiguration<IncidentParticipant>
{
    public void Configure(EntityTypeBuilder<IncidentParticipant> b)
    {
        b.ToTable("IncidentParticipants");
        b.HasKey(p => p.Id);
        b.Property(p => p.Role).HasMaxLength(20);
        b.HasOne<Incident>().WithMany(i => i.Participants).HasForeignKey(p => p.IncidentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<User>().WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Restrict);
        // Exactly one active Commander per incident, enforced by the database too.
        b.HasIndex(p => p.IncidentId).IsUnique()
            .HasFilter("\"Role\" = 'Commander' AND \"LeftAtUtc\" IS NULL")
            .HasDatabaseName("IX_IncidentParticipants_ActiveCommander");
    }
}

public sealed class TimelineEntryConfiguration : IEntityTypeConfiguration<TimelineEntry>
{
    public void Configure(EntityTypeBuilder<TimelineEntry> b)
    {
        b.ToTable("TimelineEntries");
        b.HasKey(t => t.Id);
        b.Property(t => t.Type).HasMaxLength(30);
        b.Property(t => t.Message).HasMaxLength(2000).IsRequired();
        b.HasIndex(t => new { t.IncidentId, t.CreatedAtUtc });
        b.HasOne<Incident>().WithMany(i => i.Timeline).HasForeignKey(t => t.IncidentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class StatusUpdateConfiguration : IEntityTypeConfiguration<StatusUpdate>
{
    public void Configure(EntityTypeBuilder<StatusUpdate> b)
    {
        b.ToTable("StatusUpdates");
        b.HasKey(s => s.Id);
        b.Property(s => s.Message).HasMaxLength(2000).IsRequired();
        b.HasIndex(s => new { s.IncidentId, s.CreatedAtUtc });
        b.HasOne<Incident>().WithMany(i => i.Updates).HasForeignKey(s => s.IncidentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<User>().WithMany().HasForeignKey(s => s.AuthorUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ActionItemConfiguration : IEntityTypeConfiguration<ActionItem>
{
    public void Configure(EntityTypeBuilder<ActionItem> b)
    {
        b.ToTable("ActionItems");
        b.HasKey(a => a.Id);
        b.Property(a => a.Title).HasMaxLength(300).IsRequired();
        b.Property(a => a.Status).HasMaxLength(20);
        b.HasOne<Incident>().WithMany(i => i.ActionItems).HasForeignKey(a => a.IncidentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne<User>().WithMany().HasForeignKey(a => a.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class PostmortemConfiguration : IEntityTypeConfiguration<Postmortem>
{
    public void Configure(EntityTypeBuilder<Postmortem> b)
    {
        b.ToTable("Postmortems");
        b.HasKey(p => p.IncidentId);
        b.Property(p => p.Summary).HasMaxLength(4000);
        b.Property(p => p.RootCause).HasMaxLength(4000);
        b.Property(p => p.Impact).HasMaxLength(4000);
        b.Property(p => p.LessonsLearned).HasMaxLength(4000);
    }
}
