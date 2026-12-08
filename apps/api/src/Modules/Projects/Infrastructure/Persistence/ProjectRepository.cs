using api.src.Infrastructure.Persistence;
using api.src.Modules.Projects.Application.Ports;
using api.src.Modules.Projects.Domain.Entities;
using api.src.Modules.Projects.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace api.src.Modules.Projects.Infrastructure.Persistence;

public sealed class ProjectRepository(PulseDbContext db) : IProjectRepository
{
    public async Task<ProjectEntity?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        var model = await db.Projects.AsNoTracking().SingleOrDefaultAsync(project => project.Id == projectId, cancellationToken);
        return model is null ? null : ToEntity(model);
    }

    public async Task<IReadOnlyList<ProjectEntity>> ListAsync(CancellationToken cancellationToken = default) =>
        (await db.Projects.AsNoTracking().OrderBy(project => project.DisplayName).ToListAsync(cancellationToken))
        .Select(ToEntity)
        .ToArray();

    public Task<bool> SlugExistsAsync(string slug, Guid? excludedProjectId = null, CancellationToken cancellationToken = default) =>
        db.Projects.AnyAsync(project => project.Slug == slug && (!excludedProjectId.HasValue || project.Id != excludedProjectId.Value), cancellationToken);

    public Task AddAsync(ProjectEntity project, CancellationToken cancellationToken = default)
    {
        db.Projects.Add(ToModel(project));
        return Task.CompletedTask;
    }

    public void Update(ProjectEntity project) => db.Projects.Update(ToModel(project));

    private static ProjectEntity ToEntity(ProjectModel model) => ProjectEntity.Rehydrate(
        model.Id, model.DisplayName, model.Slug, model.ProductionHealthUrl,
        Enum.Parse<ProjectStatus>(model.Status), model.CreatedAt, model.UpdatedAt);

    private static ProjectModel ToModel(ProjectEntity entity) => new()
    {
        Id = entity.Id,
        DisplayName = entity.DisplayName.Value,
        Slug = entity.Slug.Value,
        ProductionHealthUrl = entity.ProductionHealthUrl.Value,
        Status = entity.Status.ToString(),
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };
}
