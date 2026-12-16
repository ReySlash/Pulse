using System.Text.RegularExpressions;
using api.src.Modules.Projects.Exceptions;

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

        if (string.IsNullOrWhiteSpace(slug) ||
            slug.Length is < 3 or > 255 ||
            !ValidSlug().IsMatch(slug))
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

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$")]
    private static partial Regex ValidSlug();
}
