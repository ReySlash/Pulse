using Microsoft.Extensions.Options;

namespace api.src.Modules.Projects.Services;

public sealed class AvailabilityProbeWorker(
    IServiceScopeFactory scopeFactory,
    IOptions<AvailabilityProbeOptions> options,
    ILogger<AvailabilityProbeWorker> logger) : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly AvailabilityProbeOptions _options = options.Value;
    private readonly ILogger<AvailabilityProbeWorker> _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Create a new scope for the availability probe service
                using var scope = _scopeFactory.CreateScope();
                var probeService = scope.ServiceProvider
                    .GetRequiredService<IAvailabilityProbeService>();
                await probeService.ProbeAllAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Availability probing failed.");
            }
            // Wait for the configured interval before the next probe
            await Task.Delay(_options.IntervalMilliseconds, stoppingToken);
        }
    }
}
