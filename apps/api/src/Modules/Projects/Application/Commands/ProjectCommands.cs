namespace api.src.Modules.Projects.Application.Commands;

public sealed record CreateProjectCommand(string DisplayName, string? Slug, string ProductionHealthUrl);

public sealed record UpdateProjectCommand(
    Guid ProjectId,
    string? DisplayName = null,
    string? Slug = null,
    string? ProductionHealthUrl = null);

public sealed record ArchiveProjectCommand(Guid ProjectId);

public sealed record RestoreProjectCommand(Guid ProjectId);

public sealed record CreateProductionCredentialCommand(Guid ProjectId);

public sealed record RevokeCredentialCommand(Guid ProjectId, Guid CredentialId);

public sealed record ReplaceProductionCredentialCommand(Guid ProjectId, Guid CredentialId);
