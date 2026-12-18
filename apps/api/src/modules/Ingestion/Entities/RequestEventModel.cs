namespace api.src.Modules.Ingestion.Entities;

public sealed class RequestEventModel
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public required string RouteTemplate { get; set; }
    public int StatusCode { get; set; }
    public double DurationMs { get; set; }
    public required string Environment { get; set; }
}
