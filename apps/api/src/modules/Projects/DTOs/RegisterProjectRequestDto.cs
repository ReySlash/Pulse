using System.ComponentModel.DataAnnotations;

namespace api.src.Modules.Projects.DTOs;

public sealed record RegisterProjectRequestDto(
    [property: Required, StringLength(200, MinimumLength = 3)]
    string Name,
    [property: Required, StringLength(50, MinimumLength = 3)]
    string Environment,
    [property: Required, StringLength(2048, MinimumLength = 3), Url]
    string HealthUrl,
    [property: StringLength(255, MinimumLength = 3), RegularExpression("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    string? Slug = null);
