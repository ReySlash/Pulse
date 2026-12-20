using api.src.Modules.Ingestion.DTOs;
using api.src.Modules.Ingestion.Services;

namespace api.src.Modules.Ingestion;

public static class IngestionEndpoints
{
    public static void MapIngestionEndpoints(this WebApplication app)
    {
        // Create a new ingestion request
        app.MapPost(
            "/api/v1/ingestion/requests",
            async (
                HttpRequest request,
                IngestRequestTelemetryRequestDto telemetry,
                IIngestionService ingestionService,
                CancellationToken cancellationToken) =>
            {
                if (!request.Headers.TryGetValue("X-Ingestion-Key", out var rawKey)
                    || string.IsNullOrWhiteSpace(rawKey))
                {
                    return Results.Unauthorized();
                }

                var ingested = await ingestionService.IngestRequestAsync(
                    rawKey!,
                    telemetry,
                    cancellationToken);

                if (!ingested)
                {
                    return Results.Unauthorized();
                }

                return Results.Accepted();
            });
    }
}
