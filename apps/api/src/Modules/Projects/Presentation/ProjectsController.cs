using api.src.Modules.Projects.Application.Commands;
using api.src.Modules.Projects.Application.DTOs;
using api.src.Modules.Projects.Application.Handlers;
using api.src.Modules.Projects.Application.Queries;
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

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery]
        bool includeArchived = true,
        CancellationToken cancellationToken = default
    ) =>
        Ok(await listProjects.HandleAsync(new ListProjectsQuery(includeArchived), cancellationToken));

    [HttpGet("{projectId:guid}")]
    public async Task<IActionResult> Get(Guid projectId, CancellationToken cancellationToken = default)
        => Ok(await getProject.HandleAsync(new GetProjectQuery(projectId), cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        ProjectDto result = await createProject.HandleAsync(
            new CreateProjectCommand(request.DisplayName, request.Slug, request.ProductionHealthUrl), cancellationToken);
        return CreatedAtAction(nameof(Get), new { projectId = result.Id }, result);
    }

    [HttpPatch("{projectId:guid}")]
    public async Task<IActionResult> Update(Guid projectId, JsonElement request, CancellationToken cancellationToken = default)
    {
        var result = await updateProject.HandleAsync(
            new UpdateProjectCommand(
                projectId,
                ReadOptionalString(request, "displayName"),
                ReadOptionalString(request, "slug"),
                ReadOptionalString(request, "productionHealthUrl")), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{projectId:guid}/archive")]
    public Task<IActionResult> Archive(Guid projectId, CancellationToken cancellationToken = default) =>
        ChangeLifecycleAsync(() => archiveProject.HandleAsync(new ArchiveProjectCommand(projectId), cancellationToken));

    [HttpPost("{projectId:guid}/restore")]
    public Task<IActionResult> Restore(Guid projectId, CancellationToken cancellationToken = default) =>
        ChangeLifecycleAsync(() => restoreProject.HandleAsync(new RestoreProjectCommand(projectId), cancellationToken));

    [HttpPost("{projectId:guid}/credentials")]
    public async Task<IActionResult> CreateCredential(Guid projectId, CancellationToken cancellationToken = default)
    {
        var result = await createCredential.HandleAsync(new CreateProductionCredentialCommand(projectId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost("{projectId:guid}/credentials/{credentialId:guid}/revoke")]
    public async Task<IActionResult> RevokeCredential(Guid projectId, Guid credentialId, CancellationToken cancellationToken = default)
        => Ok(await revokeCredential.HandleAsync(new RevokeCredentialCommand(projectId, credentialId), cancellationToken));

    [HttpPost("{projectId:guid}/credentials/{credentialId:guid}/replace")]
    public async Task<IActionResult> ReplaceCredential(Guid projectId, Guid credentialId, CancellationToken cancellationToken = default)
    {
        var result = await replaceCredential.HandleAsync(new ReplaceProductionCredentialCommand(projectId, credentialId), cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    private async Task<IActionResult> ChangeLifecycleAsync<T>(Func<Task<T>> action)
        => Ok(await action());

    private static string? ReadOptionalString(JsonElement request, string propertyName)
    {
        if (request.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("Project update body must be a JSON object.", nameof(request));
        }

        if (!request.TryGetProperty(propertyName, out var value)) return null;
        if (value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            throw new ArgumentException($"Project field '{propertyName}' cannot be null.", propertyName);
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            throw new ArgumentException($"Project field '{propertyName}' must be a string.", propertyName);
        }

        return value.GetString();
    }

    public sealed record CreateProjectRequest(string DisplayName, string Slug, string ProductionHealthUrl);

}
