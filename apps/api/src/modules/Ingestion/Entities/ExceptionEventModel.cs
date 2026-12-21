namespace api.src.Modules.Ingestion.Entities;

public sealed class ExceptionEventModel
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public required string Type { get; set; }
    public required string Message { get; set; }
    public required string StackTrace { get; set; }
    public required string RouteTemplate { get; set; }
    public int StatusCode { get; set; }
    public required string Environment { get; set; }
}
