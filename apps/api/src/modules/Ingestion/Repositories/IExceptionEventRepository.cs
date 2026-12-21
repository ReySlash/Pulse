using api.src.Modules.Ingestion.Entities;

namespace api.src.Modules.Ingestion.Repositories;

public interface IExceptionEventRepository
{
    Task AddAsync(
        ExceptionEventModel exceptionEvent,
        CancellationToken cancellationToken);
}
