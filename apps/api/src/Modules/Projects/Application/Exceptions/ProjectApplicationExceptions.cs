namespace api.src.Modules.Projects.Application.Exceptions;

public sealed class ProjectNotFoundException(Guid projectId)
    : Exception($"Project '{projectId}' was not found.");

public sealed class CredentialNotFoundException(Guid credentialId)
    : Exception($"Credential '{credentialId}' was not found.");

public sealed class DuplicateProjectSlugException(string slug)
    : Exception($"Project slug '{slug}' is already in use.");

public sealed class ArchivedProjectException(Guid projectId)
    : Exception($"Archived project '{projectId}' cannot receive new project operations.");

public sealed class ActiveProductionCredentialExistsException(Guid projectId)
    : Exception($"Project '{projectId}' already has an active production credential.");
