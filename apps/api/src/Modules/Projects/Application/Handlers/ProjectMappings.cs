using api.src.Modules.Projects.Application.DTOs;
using api.src.Modules.Projects.Domain.Entities;

namespace api.src.Modules.Projects.Application.Handlers;

internal static class ProjectMappings
{
    public static ProjectDto ToDto(ProjectEntity project) => new(
        project.Id, project.DisplayName.Value, project.Slug.Value, project.ProductionHealthUrl.Value,
        project.Status, project.CreatedAt, project.UpdatedAt);

    public static IngestionCredentialDto ToDto(IngestionCredentialEntity credential) => new(
        credential.Id, credential.ProjectId, credential.Environment, credential.KeyPrefix.Value,
        credential.CreatedAt, credential.RevokedAt, credential.ReplacedByCredentialId);
}
