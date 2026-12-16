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
}

public sealed record GeneratedIngestionKey(string RawKey, string Hash);
