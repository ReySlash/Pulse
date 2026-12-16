using System.Text.RegularExpressions;

namespace api.src.Modules.Projects.ValueObjects;

public sealed partial record ProjectSlug
{
    private ProjectSlug(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static ProjectSlug Create(string? providedSlug, string projectName)
    {
        var slug = string.IsNullOrWhiteSpace(providedSlug)
            ? Normalize(projectName)
            : providedSlug;

        if (string.IsNullOrWhiteSpace(slug))
        {
            throw new InvalidProjectSlugException();
        }

        return new ProjectSlug(slug);
    }

    private static string Normalize(string name)
    {
        var normalized = name.Trim().ToLowerInvariant();
        normalized = NonSlugCharacters().Replace(normalized, "-");
        return normalized.Trim('-');
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonSlugCharacters();
}

public sealed class InvalidProjectSlugException : Exception;
