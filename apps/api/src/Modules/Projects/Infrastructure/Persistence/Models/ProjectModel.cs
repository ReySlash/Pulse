namespace api.src.Modules.Projects.Infrastructure.Persistence.Models;

public sealed class ProjectModel
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string ProductionHealthUrl { get; set; } = null!;
    public string Status { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public ICollection<IngestionCredentialModel> IngestionCredentials { get; set; } = new List<IngestionCredentialModel>();
}
