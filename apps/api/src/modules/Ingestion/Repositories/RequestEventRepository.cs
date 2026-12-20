using api.src.Infrastructure.Persistence;
using api.src.Modules.Ingestion.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.src.Modules.Ingestion.Repositories;

public sealed class RequestEventRepository(PulseDbContext db) : IRequestEventRepository
{
    public Task<List<RequestEventModel>> ListSinceAsync(
        Guid projectId,
        DateTimeOffset since,
        CancellationToken cancellationToken)
    {
        return db.RequestEvents
            .AsNoTracking()
            .Where(requestEvent =>
                requestEvent.ProjectId == projectId
                && requestEvent.Timestamp >= since)
            .OrderBy(requestEvent => requestEvent.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        RequestEventModel requestEvent,
        CancellationToken cancellationToken)
    {
        db.RequestEvents.Add(requestEvent);
        await db.SaveChangesAsync(cancellationToken);
    }
}
