namespace api.src.Modules.Projects.Services;

public interface IProjectMetricsService
{
    Task<ProjectMetrics?> GetAsync(
        Guid projectId,
        string range,
        CancellationToken cancellationToken);
}
