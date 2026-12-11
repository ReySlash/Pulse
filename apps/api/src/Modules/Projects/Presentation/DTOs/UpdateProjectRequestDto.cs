using System.Text.Json;

namespace api.src.Modules.Projects.Presentation.DTOs;

public sealed record UpdateProjectRequestDto(
    string? DisplayName,
    string? Slug,
    string? ProductionHealthUrl)
{
    public static UpdateProjectRequestDto Parse(JsonElement request)
    {
        if (request.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException("Project update body must be a JSON object.", nameof(request));
        }

        return new UpdateProjectRequestDto(
            ReadOptionalString(request, "displayName"),
            ReadOptionalString(request, "slug"),
            ReadOptionalString(request, "productionHealthUrl"));
    }

    private static string? ReadOptionalString(JsonElement request, string propertyName)
    {
        if (!request.TryGetProperty(propertyName, out var value)) return null;
        if (value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            throw new ArgumentException($"Project field '{propertyName}' cannot be null.", propertyName);
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            throw new ArgumentException($"Project field '{propertyName}' must be a string.", propertyName);
        }

        return value.GetString();
    }
}
