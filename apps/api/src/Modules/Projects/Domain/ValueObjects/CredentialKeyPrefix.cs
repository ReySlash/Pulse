namespace api.src.Modules.Projects.Domain.ValueObjects;

public sealed record CredentialKeyPrefix
{
    public string Value { get; }

    private CredentialKeyPrefix(string value) => Value = value;

    public static CredentialKeyPrefix Create(string keyPrefix)
    {
        ArgumentNullException.ThrowIfNull(keyPrefix);
        var normalized = keyPrefix.Trim();
        if (normalized.Length is < 1 or > 64)
        {
            throw new ArgumentException("Key prefix must contain between 1 and 64 characters.", nameof(keyPrefix));
        }

        return new CredentialKeyPrefix(normalized);
    }

    public override string ToString() => Value;
}
