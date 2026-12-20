namespace api.src.Modules.Projects.Services;

public interface IAvailabilityProbeService
{
    Task ProbeAllAsync(CancellationToken cancellationToken);
}
