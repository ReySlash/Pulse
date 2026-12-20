using api.src.Modules.Projects.DTOs;
using api.src.Modules.Projects.Entities;
using api.src.Modules.Projects.Repositories;
using api.src.Modules.Projects.ValueObjects;

namespace api.src.Modules.Projects.Services;

public sealed class ProjectService(
    IIngestionKeyService ingestionKeyService,
    IProjectRepository projectRepository) : IProjectService
{
    private readonly IIngestionKeyService _ingestionKeyService = ingestionKeyService;
    private readonly IProjectRepository _projectRepository = projectRepository;

    public Task<List<ProjectModel>> ListAsync(CancellationToken cancellationToken)
    {
        return _projectRepository.ListAsync(cancellationToken);
    }

    public async Task<ProjectAvailabilityResponse?> GetAvailabilityAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);

        if (project is null)
        {
            return null;
        }

        var incidents = await _projectRepository.ListIncidentsAsync(
            projectId,
            cancellationToken);

        return new ProjectAvailabilityResponse(
            project.AvailabilityStatus,
            incidents.Select(incident => new ProjectAvailabilityIncidentResponse(
                incident.StartedAt,
                incident.ResolvedAt)).ToArray());
    }

    public async Task<string?> RotateIngestionKeyAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        GeneratedIngestionKey ingestionKey = _ingestionKeyService.Generate();
        bool updated = await _projectRepository.RotateIngestionKeyAsync(
            projectId,
            ingestionKey.Hash,
            cancellationToken);

        return updated ? ingestionKey.RawKey : null;
    }

    public async Task<ProjectRegistrationResult> RegisterAsync(
        RegisterProjectRequestDto request,
        CancellationToken cancellationToken)
    {
        var slug = ProjectSlug.Create(request.Slug, request.Name);
        var healthUrl = HealthUrl.Create(request.HealthUrl);

        var project = new ProjectModel
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Slug = slug.Value,
            Environment = request.Environment,
            HealthUrl = healthUrl.Value,
            IngestionKeyHash = string.Empty,
            AvailabilityStatus = "unknown",
            CreatedAt = DateTimeOffset.UtcNow,
        };

        var ingestionKey = _ingestionKeyService.Generate();
        project.IngestionKeyHash = ingestionKey.Hash;

        await _projectRepository.AddAsync(project, cancellationToken);

        return new ProjectRegistrationResult(project, ingestionKey.RawKey);
    }
}

public sealed record ProjectRegistrationResult(ProjectModel Project, string IngestionKey);
