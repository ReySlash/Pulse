using api.src.Modules.Ingestion.Entities;

namespace api.src.Modules.Ingestion.Repositories;

public interface IExceptionEventRepository
{
    Task<List<ExceptionEventModel>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task AddAsync(
        ExceptionEventModel exceptionEvent,
        CancellationToken cancellationToken);
}
