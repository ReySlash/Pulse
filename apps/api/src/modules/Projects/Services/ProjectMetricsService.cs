using api.src.Modules.Ingestion.Repositories;

namespace api.src.Modules.Projects.Services;

public sealed class ProjectMetricsService(RequestEventRepository requestEventRepository)
{
    private readonly RequestEventRepository _requestEventRepository = requestEventRepository;

    public async Task<ProjectMetrics?> GetAsync(
        Guid projectId,
        string range,
        CancellationToken cancellationToken)
    {
        if (range != "24h")
        {
            return null;
        }

        var requestEvents = await _requestEventRepository.ListSinceAsync(
            projectId,
            DateTimeOffset.UtcNow.AddHours(-24),
            cancellationToken);

        if (requestEvents.Count == 0)
        {
            return new ProjectMetrics(0, 0d, 0d);
        }

        var durations = requestEvents
            .Select(requestEvent => requestEvent.DurationMs)
            .OrderBy(duration => duration)
            .ToArray();
        var percentileRank = Math.Max(1, (int)Math.Ceiling(durations.Length * 0.95));
        var errorCount = requestEvents.Count(requestEvent =>
            requestEvent.StatusCode is >= 500 and <= 599);

        return new ProjectMetrics(
            requestEvents.Count,
            (double)errorCount / requestEvents.Count,
            durations[percentileRank - 1]);
    }
}

public sealed record ProjectMetrics(
    int RequestVolume,
    double ErrorRate,
    double P95Duration);
