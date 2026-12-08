using api.src.Modules.Projects.Application.Commands;
using api.src.Modules.Projects.Application.DTOs;
using api.src.Modules.Projects.Application.Exceptions;
using api.src.Modules.Projects.Application.Ports;
using api.src.Modules.Projects.Domain.Entities;
using api.src.Modules.Projects.Domain.ValueObjects;

namespace api.src.Modules.Projects.Application.Handlers;

public sealed class CreateProjectCommandHandler(
    IProjectRepository projects,
    IProjectsUnitOfWork unitOfWork,
    TimeProvider timeProvider)
{
    public async Task<ProjectDto> HandleAsync(CreateProjectCommand command, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = ProjectSlug.Create(command.Slug).Value;
        if (await projects.SlugExistsAsync(normalizedSlug, cancellationToken: cancellationToken))
        {
            throw new DuplicateProjectSlugException(normalizedSlug);
        }

        var project = ProjectEntity.Create(command.DisplayName, normalizedSlug, command.ProductionHealthUrl, timeProvider.GetUtcNow());
        await projects.AddAsync(project, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ProjectMappings.ToDto(project);
    }
}
public sealed class UpdateProjectCommandHandler(
    IProjectRepository projects,
    IProjectsUnitOfWork unitOfWork,
    TimeProvider timeProvider)
{
    public async Task<ProjectDto> HandleAsync(UpdateProjectCommand command, CancellationToken cancellationToken = default)
    {
        if (command.DisplayName is null && command.Slug is null && command.ProductionHealthUrl is null)
        {
            throw new ArgumentException("At least one project field must be supplied for update.", nameof(command));
        }

        var project = await projects.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new ProjectNotFoundException(command.ProjectId);

        if (command.Slug is not null)
        {
            var normalizedSlug = ProjectSlug.Create(command.Slug).Value;
            if (!string.Equals(project.Slug.Value, normalizedSlug, StringComparison.Ordinal) &&
                await projects.SlugExistsAsync(normalizedSlug, project.Id, cancellationToken))
            {
                throw new DuplicateProjectSlugException(normalizedSlug);
            }

            project.ChangeSlug(normalizedSlug, timeProvider.GetUtcNow());
        }

        if (command.DisplayName is not null) project.Rename(command.DisplayName, timeProvider.GetUtcNow());
        if (command.ProductionHealthUrl is not null) project.ChangeHealthUrl(command.ProductionHealthUrl, timeProvider.GetUtcNow());

        projects.Update(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ProjectMappings.ToDto(project);
    }
}
public sealed class ArchiveProjectCommandHandler(
    IProjectRepository projects,
    IProjectsUnitOfWork unitOfWork,
    TimeProvider timeProvider)
{
    public async Task<ProjectDto> HandleAsync(ArchiveProjectCommand command, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new ProjectNotFoundException(command.ProjectId);
        project.Archive(timeProvider.GetUtcNow());
        projects.Update(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ProjectMappings.ToDto(project);
    }
}

public sealed class RestoreProjectCommandHandler(
    IProjectRepository projects,
    IProjectsUnitOfWork unitOfWork,
    TimeProvider timeProvider)
{
    public async Task<ProjectDto> HandleAsync(RestoreProjectCommand command, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new ProjectNotFoundException(command.ProjectId);
        project.Restore(timeProvider.GetUtcNow());
        projects.Update(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ProjectMappings.ToDto(project);
    }
}

public sealed class CreateProductionCredentialCommandHandler(
    IProjectRepository projects,
    IIngestionCredentialRepository credentials,
    IProjectsUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ICredentialMaterialGenerator materialGenerator)
{
    public async Task<IssuedIngestionCredentialDto> HandleAsync(CreateProductionCredentialCommand command, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new ProjectNotFoundException(command.ProjectId);
        if (project.Status == ProjectStatus.Archived) throw new ArchivedProjectException(project.Id);
        if (await credentials.HasActiveProductionCredentialAsync(project.Id, cancellationToken))
        {
            throw new ActiveProductionCredentialExistsException(project.Id);
        }

        var material = materialGenerator.Generate();
        var credential = IngestionCredentialEntity.Create(project.Id, IngestionEnvironment.Production, material.KeyPrefix, material.KeyHash, timeProvider.GetUtcNow());
        await credentials.AddAsync(credential, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new IssuedIngestionCredentialDto(ProjectMappings.ToDto(credential), material.Secret);
    }
}

public sealed class RevokeCredentialCommandHandler(
    IProjectRepository projects,
    IIngestionCredentialRepository credentials,
    IProjectsUnitOfWork unitOfWork,
    TimeProvider timeProvider)
{
    public async Task<IngestionCredentialDto> HandleAsync(RevokeCredentialCommand command, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new ProjectNotFoundException(command.ProjectId);
        var credential = await credentials.GetByIdAsync(command.CredentialId, cancellationToken)
            ?? throw new CredentialNotFoundException(command.CredentialId);
        if (credential.ProjectId != project.Id) throw new CredentialNotFoundException(command.CredentialId);

        credential.Revoke(timeProvider.GetUtcNow());
        credentials.Update(credential);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ProjectMappings.ToDto(credential);
    }
}

public sealed class ReplaceProductionCredentialCommandHandler(
    IProjectRepository projects,
    IIngestionCredentialRepository credentials,
    TimeProvider timeProvider,
    ICredentialMaterialGenerator materialGenerator)
{
    public async Task<IssuedIngestionCredentialDto> HandleAsync(ReplaceProductionCredentialCommand command, CancellationToken cancellationToken = default)
    {
        var project = await projects.GetByIdAsync(command.ProjectId, cancellationToken)
            ?? throw new ProjectNotFoundException(command.ProjectId);
        if (project.Status == ProjectStatus.Archived) throw new ArchivedProjectException(project.Id);

        var current = await credentials.GetByIdAsync(command.CredentialId, cancellationToken)
            ?? throw new CredentialNotFoundException(command.CredentialId);
        if (current.ProjectId != project.Id || current.Environment != IngestionEnvironment.Production)
        {
            throw new CredentialNotFoundException(command.CredentialId);
        }

        var material = materialGenerator.Generate();
        var replacement = IngestionCredentialEntity.Create(project.Id, IngestionEnvironment.Production, material.KeyPrefix, material.KeyHash, timeProvider.GetUtcNow());
        current.ReplaceWith(replacement, timeProvider.GetUtcNow());
        await credentials.ReplaceAsync(current, replacement, cancellationToken);
        return new IssuedIngestionCredentialDto(ProjectMappings.ToDto(replacement), material.Secret);
    }
}
