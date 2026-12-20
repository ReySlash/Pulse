using api.src.Infrastructure.Persistence;
using api.src.Modules.Projects.Entities;
using api.src.Modules.Projects.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace api.src.Modules.Projects.Repositories;

public sealed class ProjectRepository(PulseDbContext db) : IProjectRepository
{
    public Task<ProjectModel?> GetByIdAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        return db.Projects
            .AsNoTracking()
            .SingleOrDefaultAsync(project => project.Id == projectId, cancellationToken);
    }

    public Task<List<ProjectModel>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Projects
            .AsNoTracking()
            .OrderBy(project => project.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAvailabilityAsync(
        Guid projectId,
        string status,
        int consecutiveProbeFailures,
        DateTimeOffset? incidentStartedAt,
        CancellationToken cancellationToken)
    {
        await db.Projects
            .Where(project => project.Id == projectId)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(project => project.AvailabilityStatus, status)
                    .SetProperty(
                        project => project.ConsecutiveProbeFailures,
                        consecutiveProbeFailures)
                    .SetProperty(
                        project => project.AvailabilityIncidentStartedAt,
                        incidentStartedAt),
                cancellationToken);
    }

    public Task<List<AvailabilityIncidentModel>> ListIncidentsAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        return db.AvailabilityIncidents
            .AsNoTracking()
            .Where(incident => incident.ProjectId == projectId)
            .OrderByDescending(incident => incident.StartedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddIncidentAsync(
        Guid projectId,
        DateTimeOffset startedAt,
        CancellationToken cancellationToken)
    {
        db.AvailabilityIncidents.Add(new AvailabilityIncidentModel
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            StartedAt = startedAt,
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    public Task ResolveOpenIncidentsAsync(
        Guid projectId,
        DateTimeOffset resolvedAt,
        CancellationToken cancellationToken)
    {
        return db.AvailabilityIncidents
            .Where(incident => incident.ProjectId == projectId && incident.ResolvedAt == null)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    incident => incident.ResolvedAt,
                    resolvedAt),
                cancellationToken);
    }

    public async Task<bool> RotateIngestionKeyAsync(
        Guid projectId,
        string ingestionKeyHash,
        CancellationToken cancellationToken)
    {
        var affectedRows = await db.Projects
            .Where(project => project.Id == projectId)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    project => project.IngestionKeyHash,
                    ingestionKeyHash),
                cancellationToken);

        return affectedRows > 0;
    }

    public async Task AddAsync(ProjectModel project, CancellationToken cancellationToken)
    {
        db.Projects.Add(project);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
            })
        {
            throw new DuplicateProjectSlugException(project.Slug, exception);
        }
    }
}
