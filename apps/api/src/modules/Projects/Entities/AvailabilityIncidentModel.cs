namespace api.src.Modules.Projects.Entities;

public sealed class AvailabilityIncidentModel
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? ResolvedAt { get; set; }
}
