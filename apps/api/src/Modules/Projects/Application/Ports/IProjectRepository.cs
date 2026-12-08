using api.src.Modules.Projects.Domain.Entities;

namespace api.src.Modules.Projects.Application.Ports;

public interface IProjectRepository
{
    Task<ProjectEntity?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProjectEntity>> ListAsync(CancellationToken cancellationToken = default);
    Task<bool> SlugExistsAsync(string slug, Guid? excludedProjectId = null, CancellationToken cancellationToken = default);
    Task AddAsync(ProjectEntity project, CancellationToken cancellationToken = default);
    void Update(ProjectEntity project);
}
