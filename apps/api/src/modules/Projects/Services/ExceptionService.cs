using api.src.Modules.Ingestion.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace api.src.Modules.Projects.Services;

public sealed class ExceptionService(IExceptionEventRepository exceptionEventRepository)
    : IExceptionService
{
    public async Task<IReadOnlyList<ExceptionGroup>> ListGroupsAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        var exceptionEvents = await exceptionEventRepository.ListByProjectAsync(
            projectId,
            cancellationToken);

        return [.. exceptionEvents
            .GroupBy(exceptionEvent => new
            {
                exceptionEvent.Type,
                exceptionEvent.Message,
                exceptionEvent.RouteTemplate,
            })
            .Select(group => new ExceptionGroup(
                CreateGroupId(group.Key.Type, group.Key.Message, group.Key.RouteTemplate),
                group.Key.Type,
                group.Key.Message,
                group.Key.RouteTemplate,
                group.Count()))];
    }

    public async Task<ExceptionGroupDetails?> GetGroupDetailsAsync(
        Guid projectId,
        string groupId,
        CancellationToken cancellationToken)
    {
        // Get all exception events for the project
        var exceptionEvents = await exceptionEventRepository.ListByProjectAsync(
            projectId,
            cancellationToken);
        
        // Find the group with the matching ID
        var group = exceptionEvents
            .GroupBy(exceptionEvent => new
            {
                exceptionEvent.Type,
                exceptionEvent.Message,
                exceptionEvent.RouteTemplate,
            })
            .Select(events => new
            {
                Group = new ExceptionGroup(
                    CreateGroupId(
                        events.Key.Type,
                        events.Key.Message,
                        events.Key.RouteTemplate),
                    events.Key.Type,
                    events.Key.Message,
                    events.Key.RouteTemplate,
                    events.Count()),
                Examples = events
                    .OrderByDescending(exceptionEvent => exceptionEvent.Timestamp)
                    .Take(5)
                    .Select(exceptionEvent => new ExceptionExample(
                        exceptionEvent.Timestamp,
                        exceptionEvent.Type,
                        exceptionEvent.Message,
                        exceptionEvent.StackTrace,
                        exceptionEvent.RouteTemplate,
                        exceptionEvent.StatusCode,
                        exceptionEvent.Environment))
                    .ToArray(),
            })
            .SingleOrDefault(result => result.Group.Id == groupId);
        // Return the group details or null if not found
        return group is null
            ? null
            : new ExceptionGroupDetails(group.Group, group.Examples);
    }

    private static string CreateGroupId(string type, string message, string route)
    {
        var identity = Encoding.UTF8.GetBytes($"{type}\0{message}\0{route}");
        var hash = Convert.ToBase64String(SHA256.HashData(identity)[..16]);
        return hash.Replace('+', '-').Replace('/', '_').TrimEnd('=');
    }
}

public sealed record ExceptionGroup(
    string Id,
    string Type,
    string Message,
    string Route,
    int Count);

public sealed record ExceptionGroupDetails(
    ExceptionGroup Group,
    IReadOnlyList<ExceptionExample> Examples);

public sealed record ExceptionExample(
    DateTimeOffset Timestamp,
    string Type,
    string Message,
    string StackTrace,
    string Route,
    int StatusCode,
    string Environment);
