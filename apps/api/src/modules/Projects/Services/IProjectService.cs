using api.src.Modules.Projects.DTOs;

namespace api.src.Modules.Projects.Services;

public interface IProjectService
{
    Task<List<Entities.ProjectModel>> ListAsync(CancellationToken cancellationToken);

    Task<ProjectAvailabilityResponse?> GetAvailabilityAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task<string?> RotateIngestionKeyAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task<ProjectRegistrationResult> RegisterAsync(
        RegisterProjectRequestDto request,
        CancellationToken cancellationToken);
}
