namespace api.src.Modules.Projects.Application.Ports;

public interface IProjectsUnitOfWork
{
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
