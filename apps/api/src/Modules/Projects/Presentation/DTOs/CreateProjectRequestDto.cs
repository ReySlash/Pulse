namespace api.src.Modules.Projects.Presentation.DTOs;

public sealed record CreateProjectRequestDto(
    string DisplayName,
    string? Slug,
    string ProductionHealthUrl);
