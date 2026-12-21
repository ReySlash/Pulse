using api.src.Modules.Ingestion.DTOs;
using api.src.Modules.Ingestion.Services;

namespace api.src.Modules.Ingestion;

public static class IngestionEndpoints
{
    public static void MapIngestionEndpoints(this WebApplication app)
    {
        var ingestion = app.MapGroup("/api/v1/ingestion")
            .AddEndpointFilter<IngestionKeyHeaderFilter>();

        // Create a new ingestion request
        ingestion.MapPost(
            "/requests",
            async (
                HttpRequest request,
                IngestRequestTelemetryRequestDto telemetry,
                IIngestionService ingestionService,
                CancellationToken cancellationToken) =>
            {
                var rawKey = request.Headers["X-Ingestion-Key"].ToString();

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

        // Create a new ingestion exception
        ingestion.MapPost(
            "/exceptions",
            async (
                HttpRequest request,
                IngestExceptionTelemetryRequestDto telemetry,
                IIngestionService ingestionService,
                CancellationToken cancellationToken) =>
            {
                // Get the ingestion key from the header
                var rawKey = request.Headers["X-Ingestion-Key"].ToString();

                // Ingest the exception event
                var ingested = await ingestionService.IngestExceptionAsync(
                    rawKey!,
                    telemetry,
                    cancellationToken);

                return ingested
                    ? Results.Accepted()
                    : Results.Unauthorized();
            });
    }
}
