namespace api.src.Modules.Projects.Application.DTOs;

public sealed record IssuedIngestionCredentialDto(IngestionCredentialDto Credential, string Secret);
