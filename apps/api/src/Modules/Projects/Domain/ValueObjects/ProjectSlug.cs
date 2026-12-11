using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace api.src.Modules.Projects.Domain.ValueObjects;

public sealed record ProjectSlug
{
    private static readonly Regex Pattern = new("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string Value { get; }

    private ProjectSlug(string value) => Value = value;

    public static ProjectSlug CreateFromDisplayName(string displayName)
    {
        ArgumentNullException.ThrowIfNull(displayName);

        var builder = new StringBuilder();
        var decomposed = displayName.Trim().Normalize(NormalizationForm.FormD);
        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            var normalizedCharacter = char.ToLowerInvariant(character);
            if ((normalizedCharacter >= 'a' && normalizedCharacter <= 'z') ||
                (normalizedCharacter >= '0' && normalizedCharacter <= '9'))
            {
                builder.Append(normalizedCharacter);
            }
            else if (builder.Length > 0 && builder[^1] != '-')
            {
                builder.Append('-');
            }
        }

        var generated = builder.ToString().Trim('-');
        if (generated.Length > 100)
        {
            generated = generated[..100].TrimEnd('-');
        }

        if (generated.Length == 0)
        {
            throw new ArgumentException("Display name must contain letters or numbers to generate a slug.", nameof(displayName));
        }

        return Create(generated);
    }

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
