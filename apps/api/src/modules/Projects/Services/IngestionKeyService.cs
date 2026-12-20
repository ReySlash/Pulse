using System.Security.Cryptography;
using Microsoft.AspNetCore.Identity;

namespace api.src.Modules.Projects.Services;

public sealed class IngestionKeyService : IIngestionKeyService
{
    private readonly PasswordHasher<object> passwordHasher = new();

    public GeneratedIngestionKey Generate()
    {
        string rawKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        string hash = passwordHasher.HashPassword(new object(), rawKey);

        return new GeneratedIngestionKey(rawKey, hash);
    }

    public bool Verify(string hash, string rawKey)
    {
        PasswordVerificationResult result = passwordHasher.VerifyHashedPassword(new object(), hash, rawKey);

        return result is PasswordVerificationResult.Success
            or PasswordVerificationResult.SuccessRehashNeeded;
    }
}

public sealed record GeneratedIngestionKey(string RawKey, string Hash);
