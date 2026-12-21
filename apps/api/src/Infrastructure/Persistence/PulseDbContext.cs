using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using api.src.Modules.Auth.Entities;
using api.src.Modules.Ingestion.Entities;
using api.src.Modules.Projects.Entities;

namespace api.src.Infrastructure.Persistence;

public sealed class PulseDbContext(DbContextOptions<PulseDbContext> options)
    : IdentityDbContext<UserModel>(options)
{
    public DbSet<ProjectModel> Projects => Set<ProjectModel>();
    public DbSet<AvailabilityIncidentModel> AvailabilityIncidents => Set<AvailabilityIncidentModel>();
    public DbSet<RequestEventModel> RequestEvents => Set<RequestEventModel>();
    public DbSet<ExceptionEventModel> ExceptionEvents => Set<ExceptionEventModel>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ProjectModel>(entity =>
        {
            entity.HasKey(project => project.Id);
            entity.Property(project => project.Name).HasMaxLength(200).IsRequired();
            entity.Property(project => project.Slug).HasMaxLength(255).IsRequired();
            entity.Property(project => project.Environment).HasMaxLength(50).IsRequired();
            entity.Property(project => project.HealthUrl).HasMaxLength(2048).IsRequired();
            entity.Property(project => project.IngestionKeyHash).HasMaxLength(256).IsRequired();
            entity.Property(project => project.AvailabilityStatus)
                .HasMaxLength(20)
                .IsRequired();
            entity.Property(project => project.ConsecutiveProbeFailures).IsRequired();
            entity.Property(project => project.AvailabilityIncidentStartedAt);
            entity.Property(project => project.CreatedAt).IsRequired();
            entity.HasIndex(project => project.Slug).IsUnique();
        });

        builder.Entity<RequestEventModel>(entity =>
        {
            entity.HasKey(requestEvent => requestEvent.Id);
            entity.Property(requestEvent => requestEvent.RouteTemplate)
                .HasMaxLength(2048)
                .IsRequired();
            entity.Property(requestEvent => requestEvent.Environment)
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(requestEvent => requestEvent.Timestamp).IsRequired();
            entity.Property(requestEvent => requestEvent.StatusCode).IsRequired();
            entity.Property(requestEvent => requestEvent.DurationMs).IsRequired();
            entity.HasIndex(requestEvent => new
            {
                requestEvent.ProjectId,
                requestEvent.Timestamp,
            });
        });

        builder.Entity<AvailabilityIncidentModel>(entity =>
        {
            entity.HasKey(incident => incident.Id);
            entity.Property(incident => incident.ProjectId).IsRequired();
            entity.Property(incident => incident.StartedAt).IsRequired();
            entity.Property(incident => incident.ResolvedAt);
            entity.HasIndex(incident => new
            {
                incident.ProjectId,
                incident.StartedAt,
            });
        });

        builder.Entity<ExceptionEventModel>(entity =>
        {
            entity.HasKey(exceptionEvent => exceptionEvent.Id);
            entity.Property(exceptionEvent => exceptionEvent.Type).IsRequired();
            entity.Property(exceptionEvent => exceptionEvent.Message).IsRequired();
            entity.Property(exceptionEvent => exceptionEvent.StackTrace).IsRequired();
            entity.Property(exceptionEvent => exceptionEvent.RouteTemplate).IsRequired();
            entity.Property(exceptionEvent => exceptionEvent.Environment).IsRequired();
            entity.Property(exceptionEvent => exceptionEvent.Timestamp).IsRequired();
            entity.Property(exceptionEvent => exceptionEvent.StatusCode).IsRequired();
            entity.HasIndex(exceptionEvent => new
            {
                exceptionEvent.ProjectId,
                exceptionEvent.Timestamp,
            });
        });
    }
}
