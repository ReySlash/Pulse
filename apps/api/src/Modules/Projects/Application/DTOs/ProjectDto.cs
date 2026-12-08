using api.src.Modules.Projects.Domain.Entities;

namespace api.src.Modules.Projects.Application.DTOs;

public sealed record ProjectDto(
    Guid Id,
    string DisplayName,
    string Slug,
    string ProductionHealthUrl,
    ProjectStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
