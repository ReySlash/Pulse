using api.src.Modules.Projects.Application.Commands;
using api.src.Modules.Projects.Application.DTOs;
using api.src.Modules.Projects.Application.Handlers;
using api.src.Modules.Projects.Application.Queries;
using api.src.Modules.Projects.Presentation.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace api.src.Modules.Projects.Presentation;

[ApiController]
[Authorize]
[Route("api/projects")]
public sealed class ProjectsController(
    CreateProjectCommandHandler createProject,
    UpdateProjectCommandHandler updateProject,
    ArchiveProjectCommandHandler archiveProject,
    RestoreProjectCommandHandler restoreProject,
    GetProjectQueryHandler getProject,
    ListProjectsQueryHandler listProjects,
    CreateProductionCredentialCommandHandler createCredential,
    RevokeCredentialCommandHandler revokeCredential,
    ReplaceProductionCredentialCommandHandler replaceCredential) : ControllerBase
{

    // GET /api/projects - List all projects
    [HttpGet]
    public async Task<IActionResult> ListProjects(
        [FromQuery]
        bool includeArchived = true,
        CancellationToken cancellationToken = default
    ) =>
        Ok(await listProjects.HandleAsync(new ListProjectsQuery(includeArchived), cancellationToken));

    // GET /api/projects/{projectId} - Get a specific project
    [HttpGet("{projectId:guid}")]
    public async Task<IActionResult> GetProjectById(Guid projectId, CancellationToken cancellationToken = default)
        => Ok(await getProject.HandleAsync(new GetProjectQuery(projectId), cancellationToken));


    // POST /api/projects - Create a new project
    [HttpPost]
    public async Task<IActionResult> CreateProject(CreateProjectRequestDto request, CancellationToken cancellationToken = default)
    {
        ProjectDto result = await createProject.HandleAsync(
            new CreateProjectCommand(request.DisplayName, request.Slug, request.ProductionHealthUrl), cancellationToken);
        return CreatedAtAction(nameof(GetProjectById), new { projectId = result.Id }, result);
    }

    [HttpPatch("{projectId:guid}")]
    public async Task<IActionResult> UpdateProject(Guid projectId, JsonElement request, CancellationToken cancellationToken = default)
    {
        var updateRequest = UpdateProjectRequestDto.Parse(request);
        ProjectDto result = await updateProject.HandleAsync(
            new UpdateProjectCommand(
                projectId,
                updateRequest.DisplayName,
                updateRequest.Slug,
                updateRequest.ProductionHealthUrl), cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{projectId:guid}/archive")]
    public Task<IActionResult> ArchiveProject(Guid projectId, CancellationToken cancellationToken = default) =>
        ChangeLifecycleAsync(() => archiveProject.HandleAsync(new ArchiveProjectCommand(projectId), cancellationToken));

    [HttpPatch("{projectId:guid}/restore")]
    public Task<IActionResult> RestoreProject(Guid projectId, CancellationToken cancellationToken = default) =>
        ChangeLifecycleAsync(() => restoreProject.HandleAsync(new RestoreProjectCommand(projectId), cancellationToken));

    [HttpPost("{projectId:guid}/credentials")]
    public async Task<IActionResult> CreateProjectCredential(Guid projectId, CancellationToken cancellationToken = default)
    {
        var result = await createCredential.HandleAsync(new CreateProductionCredentialCommand(projectId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPatch("{projectId:guid}/credentials/{credentialId:guid}/revoke")]
    public async Task<IActionResult> RevokeProjectCredential(Guid projectId, Guid credentialId, CancellationToken cancellationToken = default)
        => Ok(await revokeCredential.HandleAsync(new RevokeCredentialCommand(projectId, credentialId), cancellationToken));

    [HttpPost("{projectId:guid}/credentials/{credentialId:guid}/replace")]
    public async Task<IActionResult> ReplaceProjectCredential(Guid projectId, Guid credentialId, CancellationToken cancellationToken = default)
    {
        var result = await replaceCredential.HandleAsync(new ReplaceProductionCredentialCommand(projectId, credentialId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    private async Task<IActionResult> ChangeLifecycleAsync<T>(Func<Task<T>> action)
        => Ok(await action());

}