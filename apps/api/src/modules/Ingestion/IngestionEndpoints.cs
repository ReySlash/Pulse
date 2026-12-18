using api.src.Modules.Ingestion.DTOs;
using api.src.Modules.Ingestion.Entities;
using api.src.Modules.Ingestion.Repositories;
using api.src.Modules.Projects.Repositories;
using api.src.Modules.Projects.Services;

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
                ProjectRepository projectRepository,
                IngestionKeyService ingestionKeyService,
                RequestEventRepository requestEventRepository,
                CancellationToken cancellationToken) =>
            {
                if (!request.Headers.TryGetValue("X-Ingestion-Key", out var rawKey)
                    || string.IsNullOrWhiteSpace(rawKey))
                {
                    return Results.Unauthorized();
                }

                var projects = await projectRepository.ListAsync(cancellationToken);
                var project = projects.FirstOrDefault(project =>
                    ingestionKeyService.Verify(project.IngestionKeyHash, rawKey!));

                if (project is null)
                {
                    return Results.Unauthorized();
                }

                await requestEventRepository.AddAsync(
                    new RequestEventModel
                    {
                        Id = Guid.NewGuid(),
                        ProjectId = project.Id,
                        Timestamp = telemetry.Timestamp!.Value,
                        RouteTemplate = telemetry.RouteTemplate!,
                        StatusCode = telemetry.StatusCode!.Value,
                        DurationMs = telemetry.DurationMs!.Value,
                        Environment = telemetry.Environment!,
                    },
                    cancellationToken);

                return Results.Accepted();
            });
    }
}
