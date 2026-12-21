using api.src.Modules.Ingestion.Repositories;

namespace api.src.Modules.Projects.Services;

public sealed class ExceptionService(IExceptionEventRepository exceptionEventRepository)
    : IExceptionService
{
    public async Task<IReadOnlyList<ExceptionGroup>> ListGroupsAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        // Get all exception events for the project
        var exceptionEvents = await exceptionEventRepository.ListByProjectAsync(
            projectId,
            cancellationToken);

        // Group the exception events by type, message, and route template
        return [.. exceptionEvents
            .GroupBy(exceptionEvent => new
            {
                exceptionEvent.Type,
                exceptionEvent.Message,
                exceptionEvent.RouteTemplate,
            })
            .Select(group => new ExceptionGroup(
                group.Key.Type,
                group.Key.Message,
                group.Key.RouteTemplate,
                group.Count()))];
    }
}

public sealed record ExceptionGroup(
    string Type,
    string Message,
    string Route,
    int Count);
