using api.src.Modules.Projects.Application.DTOs;
using api.src.Modules.Projects.Application.Exceptions;
using api.src.Modules.Projects.Application.Ports;
using api.src.Modules.Projects.Application.Queries;
using api.src.Modules.Projects.Domain.Entities;

namespace api.src.Modules.Projects.Application.Handlers;

public sealed class GetProjectQueryHandler(IProjectRepository projects)
{
    // Gets a project by its ID.
    public async Task<ProjectDto> HandleAsync(GetProjectQuery query, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetByIdAsync(query.ProjectId, cancellationToken)
            ?? throw new ProjectNotFoundException(query.ProjectId);
        return ProjectMappings.ToDto(project);
    }
}

public sealed class ListProjectsQueryHandler(IProjectRepository projects)
{
    /// Lists all projects, optionally including archived ones.
    public async Task<IReadOnlyList<ProjectDto>> HandleAsync(ListProjectsQuery query, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ProjectEntity> items = await projects.ListAsync(cancellationToken);
        return [.. items
            .Where(project => query.IncludeArchived || project.Status == ProjectStatus.Active)
            .Select(ProjectMappings.ToDto)];
    }
}
