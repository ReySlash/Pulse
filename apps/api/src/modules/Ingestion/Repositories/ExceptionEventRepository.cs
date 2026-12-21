using api.src.Infrastructure.Persistence;
using api.src.Modules.Ingestion.Entities;

namespace api.src.Modules.Ingestion.Repositories;

public sealed class ExceptionEventRepository(PulseDbContext db) : IExceptionEventRepository
{
    public async Task AddAsync(
        ExceptionEventModel exceptionEvent,
        CancellationToken cancellationToken)
    {
        db.ExceptionEvents.Add(exceptionEvent);
        await db.SaveChangesAsync(cancellationToken);
    }
}
