using api.src.Modules.Projects.Entities;

namespace api.src.Modules.Projects.Repositories;

public interface IProjectRepository
{
    Task<ProjectModel?> GetByIdAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task<List<ProjectModel>> ListAsync(CancellationToken cancellationToken);

    Task UpdateAvailabilityAsync(
        Guid projectId,
        string status,
        int consecutiveProbeFailures,
        DateTimeOffset? incidentStartedAt,
        CancellationToken cancellationToken);

    Task<List<AvailabilityIncidentModel>> ListIncidentsAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task AddIncidentAsync(
        Guid projectId,
        DateTimeOffset startedAt,
        CancellationToken cancellationToken);

    Task ResolveOpenIncidentsAsync(
        Guid projectId,
        DateTimeOffset resolvedAt,
        CancellationToken cancellationToken);

    Task<bool> RotateIngestionKeyAsync(
        Guid projectId,
        string ingestionKeyHash,
        CancellationToken cancellationToken);

    Task AddAsync(ProjectModel project, CancellationToken cancellationToken);
}
