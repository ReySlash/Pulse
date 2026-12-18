using System.Security.Cryptography;
using api.src.Modules.Projects.Entities;
using Microsoft.AspNetCore.Identity;

namespace api.src.Modules.Projects.Services;

public sealed class IngestionKeyService
{
    public GeneratedIngestionKey Generate(ProjectModel project)
    {
        var rawKey = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var hash = new PasswordHasher<ProjectModel>().HashPassword(project, rawKey);

        return new GeneratedIngestionKey(rawKey, hash);
    }

    public bool Verify(ProjectModel project, string rawKey)
    {
        var result = new PasswordHasher<ProjectModel>()
            .VerifyHashedPassword(project, project.IngestionKeyHash, rawKey);

        return result is PasswordVerificationResult.Success
            or PasswordVerificationResult.SuccessRehashNeeded;
    }
}

public sealed record GeneratedIngestionKey(string RawKey, string Hash);
