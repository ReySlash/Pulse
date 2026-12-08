namespace api.src.Modules.Projects.Application.Ports;

public sealed record GeneratedCredentialMaterial(string Secret, string KeyPrefix, byte[] KeyHash);

public interface ICredentialMaterialGenerator
{
    GeneratedCredentialMaterial Generate();
}
