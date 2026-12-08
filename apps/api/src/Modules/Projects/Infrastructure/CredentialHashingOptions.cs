namespace api.src.Modules.Projects.Infrastructure;

public sealed class CredentialHashingOptions
{
    public const string SectionName = "IngestionCredentials";
    public string HmacKeyBase64 { get; set; } = string.Empty;

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;

        try
        {
            return Convert.FromBase64String(value).Length > 0;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
