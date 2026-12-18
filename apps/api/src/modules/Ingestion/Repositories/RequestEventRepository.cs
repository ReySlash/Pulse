using api.src.Infrastructure.Persistence;
using api.src.Modules.Ingestion.Entities;

namespace api.src.Modules.Ingestion.Repositories;

public sealed class RequestEventRepository(PulseDbContext db)
{
    public async Task AddAsync(
        RequestEventModel requestEvent,
        CancellationToken cancellationToken)
    {
        db.RequestEvents.Add(requestEvent);
        await db.SaveChangesAsync(cancellationToken);
    }
}
