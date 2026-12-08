using api.src.Modules.Projects.Domain.Entities;

namespace api.src.Modules.Projects.Application.DTOs;

public sealed record IngestionCredentialDto(
    Guid Id,
    Guid ProjectId,
    IngestionEnvironment Environment,
    string KeyPrefix,
    DateTimeOffset CreatedAt,
    DateTimeOffset? RevokedAt,
    Guid? ReplacedByCredentialId);
