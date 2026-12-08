using System.Text.RegularExpressions;

namespace api.src.Modules.Projects.Domain.ValueObjects;

public sealed record ProjectSlug
{
    private static readonly Regex Pattern = new("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string Value { get; }

    private ProjectSlug(string value) => Value = value;

    public static ProjectSlug Create(string slug)
    {
        ArgumentNullException.ThrowIfNull(slug);
        var normalized = slug.Trim().ToLowerInvariant();
        if (normalized.Length is < 1 or > 100 || !Pattern.IsMatch(normalized))
        {
            throw new ArgumentException("Slug must contain only lowercase letters, numbers, and hyphens, without leading or trailing hyphens.", nameof(slug));
        }

        return new ProjectSlug(normalized);
    }

    public override string ToString() => Value;
}
