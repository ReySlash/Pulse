using System.ComponentModel.DataAnnotations;

namespace api.src.Modules.Ingestion.DTOs;

public sealed record IngestExceptionTelemetryRequestDto(
    [property: Required] DateTimeOffset? Timestamp,
    [property: Required, StringLength(500)] string? Type,
    [property: Required, StringLength(4000)] string? Message,
    [property: Required, StringLength(32768)] string? StackTrace,
    [property: Required, StringLength(2048)] string? RouteTemplate,
    [property: Required, Range(100, 599)] int? StatusCode,
    [property: Required, StringLength(50)] string? Environment);
