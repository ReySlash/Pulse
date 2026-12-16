using api.src.Modules.Projects.DTOs;
using api.src.Modules.Projects.Entities;
using api.src.Modules.Projects.Exceptions;
using api.src.Modules.Projects.Repositories;
using api.src.Modules.Projects.ValueObjects;

namespace api.src.Modules.Projects.Services;

public sealed class ProjectService(
    IngestionKeyService ingestionKeyService,
    ProjectRepository projectRepository)
{
    private readonly IngestionKeyService _ingestionKeyService = ingestionKeyService;
    private readonly ProjectRepository _projectRepository = projectRepository;

    public Task<List<ProjectModel>> ListAsync(CancellationToken cancellationToken)
    {
        return _projectRepository.ListAsync(cancellationToken);
    }

    public async Task<ProjectRegistrationResult> RegisterAsync(
        RegisterProjectRequest request,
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
            CreatedAt = DateTimeOffset.UtcNow,
        };

        var ingestionKey = _ingestionKeyService.Generate(project);
        project.IngestionKeyHash = ingestionKey.Hash;

        await _projectRepository.AddAsync(project, cancellationToken);

        return new ProjectRegistrationResult(project, ingestionKey.RawKey);
    }
}

public sealed record ProjectRegistrationResult(ProjectModel Project, string IngestionKey);
