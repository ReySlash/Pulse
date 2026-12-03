namespace api.src.Identity;

public sealed class OwnerProvisioningOptions
{
    public const string SectionName = "OwnerProvisioning";

    public string? Email { get; set; }

    public string? Password { get; set; }
}
