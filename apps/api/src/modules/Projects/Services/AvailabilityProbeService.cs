using Microsoft.Extensions.Options;

using api.src.Modules.Projects.Entities;
using api.src.Modules.Projects.Repositories;

namespace api.src.Modules.Projects.Services;

public sealed class AvailabilityProbeService(
    IProjectRepository projectRepository,
    IHttpClientFactory httpClientFactory,
    IOptions<AvailabilityProbeOptions> options) : IAvailabilityProbeService
{
    private readonly IProjectRepository _projectRepository = projectRepository;
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly AvailabilityProbeOptions _options = options.Value;

    public async Task ProbeAllAsync(CancellationToken cancellationToken)
    {
        var projects = await _projectRepository.ListAsync(cancellationToken);

        foreach (var project in projects)
        {
            await ProbeAsync(project, cancellationToken);
        }
    }

    private async Task ProbeAsync(
        ProjectModel project,
        CancellationToken cancellationToken)
    {
        var isHealthy = false;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_options.TimeoutMilliseconds);

        // Perform the HTTP GET request to the project's health URL
        try
        {
            // Use the HttpClientFactory to create a new HttpClient instance
            using var response = await _httpClientFactory
                .CreateClient("availability")
                .GetAsync(project.HealthUrl, timeout.Token);
            isHealthy = (int)response.StatusCode is >= 200 and < 300;
        }
        catch (HttpRequestException)
        {
            isHealthy = false;
        }
        catch (InvalidOperationException)
        {
            isHealthy = false;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            isHealthy = false;
        }

        // Update the project's availability status based on the probe result
        var now = DateTimeOffset.UtcNow;
        var failures = isHealthy ? 0 : project.ConsecutiveProbeFailures + 1;
        var incidentStartedAt = project.AvailabilityIncidentStartedAt;
        var status = project.AvailabilityStatus;

        // Update the availability status based on the probe result
        if (isHealthy)
        {
            status = "available";
            incidentStartedAt = null;
            await _projectRepository.ResolveOpenIncidentsAsync(
                project.Id,
                now,
                cancellationToken);
        }
        else if (failures >= 3)
        {
            status = "unavailable";
            incidentStartedAt ??= now;

            if (project.AvailabilityIncidentStartedAt is null)
            {
                await _projectRepository.AddIncidentAsync(
                    project.Id,
                    incidentStartedAt.Value,
                    cancellationToken);
            }
        }
        // Update the project in the repository with the new availability status
        await _projectRepository.UpdateAvailabilityAsync(
            project.Id,
            status,
            failures,
            incidentStartedAt,
            cancellationToken);
    }
}

public sealed class AvailabilityProbeOptions
{
    public int IntervalMilliseconds { get; init; } = 60_000;
    public int TimeoutMilliseconds { get; init; } = 2_000;
}
