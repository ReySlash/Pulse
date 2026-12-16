using api.src.Modules.Projects.Exceptions;

namespace api.src.Modules.Projects.ValueObjects;

public sealed record HealthUrl
{
    private HealthUrl(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static HealthUrl Create(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps)
        {
            throw new InvalidHealthUrlException();
        }

        return new HealthUrl(value);
    }
}
