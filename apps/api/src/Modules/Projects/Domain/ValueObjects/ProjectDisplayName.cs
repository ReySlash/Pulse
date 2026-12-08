namespace api.src.Modules.Projects.Domain.ValueObjects;

public sealed record ProjectDisplayName
{
    public string Value { get; }

    private ProjectDisplayName(string value) => Value = value;

    public static ProjectDisplayName Create(string displayName)
    {
        ArgumentNullException.ThrowIfNull(displayName);
        var normalized = displayName.Trim();
        if (normalized.Length is < 1 or > 200)
        {
            throw new ArgumentException("Display name must contain between 1 and 200 characters.", nameof(displayName));
        }

        return new ProjectDisplayName(normalized);
    }

    public override string ToString() => Value;
}
