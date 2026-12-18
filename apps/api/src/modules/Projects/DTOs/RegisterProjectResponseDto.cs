namespace api.src.Modules.Projects.DTOs;

public sealed record RegisterProjectResponseDto(
    Guid Id,
    string Name,
    string Slug,
    string Environment,
    string HealthUrl,
    string IngestionKey);
