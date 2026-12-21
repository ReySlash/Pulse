using api.src.Modules.Ingestion.DTOs;
using api.src.Modules.Ingestion.Entities;
using api.src.Modules.Ingestion.Repositories;
using api.src.Modules.Projects.Repositories;
using api.src.Modules.Projects.Services;

namespace api.src.Modules.Ingestion.Services;

public sealed class IngestionService(
    IProjectRepository projectRepository,
    IIngestionKeyService ingestionKeyService,
    IRequestEventRepository requestEventRepository,
    IExceptionEventRepository exceptionEventRepository) : IIngestionService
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

    public async Task<bool> IngestExceptionAsync(
        string rawKey,
        IngestExceptionTelemetryRequestDto telemetry,
        CancellationToken cancellationToken)
    {
        // Get all projects
        var projects = await projectRepository.ListAsync(cancellationToken);
        // Find the project that matches the ingestion key
        var project = projects.FirstOrDefault(project =>
            ingestionKeyService.Verify(project.IngestionKeyHash, rawKey));

        // If no project is found, return false
        if (project is null)
        {
            return false;
        }

        await exceptionEventRepository.AddAsync(
            new ExceptionEventModel
            {
                Id = Guid.NewGuid(),
                ProjectId = project.Id,
                Timestamp = telemetry.Timestamp!.Value,
                Type = telemetry.Type!,
                Message = telemetry.Message!,
                StackTrace = telemetry.StackTrace!,
                RouteTemplate = telemetry.RouteTemplate!,
                StatusCode = telemetry.StatusCode!.Value,
                Environment = telemetry.Environment!,
            },
            cancellationToken);

        return true;
    }
}
