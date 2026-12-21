using api.src.Modules.Ingestion.DTOs;

namespace api.src.Modules.Ingestion.Services;

public interface IIngestionService
{
    Task<bool> IngestRequestAsync(
        string rawKey,
        IngestRequestTelemetryRequestDto telemetry,
        CancellationToken cancellationToken);

    Task<bool> IngestExceptionAsync(
        string rawKey,
        IngestExceptionTelemetryRequestDto telemetry,
        CancellationToken cancellationToken);
}
