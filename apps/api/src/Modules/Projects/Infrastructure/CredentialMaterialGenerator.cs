using System.Security.Cryptography;
using System.Text;
using api.src.Modules.Projects.Application.Ports;
using Microsoft.Extensions.Options;

namespace api.src.Modules.Projects.Infrastructure;

public sealed class CredentialMaterialGenerator(IOptions<CredentialHashingOptions> options) : ICredentialMaterialGenerator
{
    public GeneratedCredentialMaterial Generate()
    {
        if (string.IsNullOrWhiteSpace(options.Value.HmacKeyBase64))
        {
            throw new InvalidOperationException("IngestionCredentials:HmacKeyBase64 must be configured before credentials can be generated.");
        }

        byte[] hmacKey;
        try
        {
            hmacKey = Convert.FromBase64String(options.Value.HmacKeyBase64);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException("IngestionCredentials:HmacKeyBase64 must be valid Base64.", exception);
        }

        var random = RandomNumberGenerator.GetBytes(32);
        var secret = $"pulse_{Base64UrlEncode(random)}";
        var prefix = secret[..Math.Min(14, secret.Length)];
        var hash = HMACSHA256.HashData(hmacKey, Encoding.UTF8.GetBytes(secret));
        return new GeneratedCredentialMaterial(secret, prefix, hash);
    }

    private static string Base64UrlEncode(byte[] bytes) => Convert.ToBase64String(bytes)
        .TrimEnd('=')
        .Replace('+', '-')
        .Replace('/', '_');
}
