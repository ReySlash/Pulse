using api.src.Modules.Ingestion.Entities;

namespace api.src.Modules.Ingestion.Repositories;

public interface IRequestEventRepository
{
    Task<List<RequestEventModel>> ListSinceAsync(
        Guid projectId,
        DateTimeOffset since,
        CancellationToken cancellationToken);

    Task AddAsync(
        RequestEventModel requestEvent,
        CancellationToken cancellationToken);
}
