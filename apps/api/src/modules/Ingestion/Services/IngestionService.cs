using api.src.Modules.Ingestion.DTOs;
using api.src.Modules.Ingestion.Entities;
using api.src.Modules.Ingestion.Repositories;
using api.src.Modules.Projects.Repositories;
using api.src.Modules.Projects.Services;

namespace api.src.Modules.Ingestion.Services;

public sealed class IngestionService(
    IProjectRepository projectRepository,
    IIngestionKeyService ingestionKeyService,
    IRequestEventRepository requestEventRepository) : IIngestionService
{
    public async Task<bool> IngestRequestAsync(
        string rawKey,
        IngestRequestTelemetryRequestDto telemetry,
        CancellationToken cancellationToken)
    {
        var projects = await projectRepository.ListAsync(cancellationToken);
        var project = projects.FirstOrDefault(project =>
            ingestionKeyService.Verify(project.IngestionKeyHash, rawKey));

        if (project is null)
        {
            return false;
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

        return true;
    }
}
