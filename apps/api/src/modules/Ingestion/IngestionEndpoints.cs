using api.src.Modules.Ingestion.DTOs;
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
                RequestTelemetryEvent _,
                ProjectRepository projectRepository,
                IngestionKeyService ingestionKeyService,
                CancellationToken cancellationToken) =>
            {
                if (!request.Headers.TryGetValue("X-Ingestion-Key", out var rawKey)
                    || string.IsNullOrWhiteSpace(rawKey))
                {
                    return Results.Unauthorized();
                }

                var projects = await projectRepository.ListAsync(cancellationToken);
                var keyMatchesProject = projects.Any(project =>
                    ingestionKeyService.Verify(project.IngestionKeyHash, rawKey!));

                return keyMatchesProject
                    ? Results.Accepted()
                    : Results.Unauthorized();
            });
    }
}
