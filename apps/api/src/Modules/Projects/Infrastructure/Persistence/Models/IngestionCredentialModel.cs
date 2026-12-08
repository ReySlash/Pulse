namespace api.src.Modules.Projects.Infrastructure.Persistence.Models;

public sealed class IngestionCredentialModel
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public ProjectModel Project { get; set; } = null!;
    public string Environment { get; set; } = null!;
    public string KeyPrefix { get; set; } = null!;
    public byte[] KeyHash { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public Guid? ReplacedByCredentialId { get; set; }
    public IngestionCredentialModel? ReplacedByCredential { get; set; }
    public ICollection<IngestionCredentialModel> ReplacedCredentials { get; set; } = new List<IngestionCredentialModel>();
}
