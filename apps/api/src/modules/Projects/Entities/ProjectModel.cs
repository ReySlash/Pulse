namespace api.src.Modules.Projects.Entities;

public sealed class ProjectModel
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public required string Environment { get; set; }
    public required string HealthUrl { get; set; }
    public required string IngestionKeyHash { get; set; }
    public required string AvailabilityStatus { get; set; }
    public int ConsecutiveProbeFailures { get; set; }
    public DateTimeOffset? AvailabilityIncidentStartedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
