using api.src.Infrastructure.Persistence;
using api.src.Modules.Ingestion.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.src.Modules.Ingestion.Repositories;

public sealed class ExceptionEventRepository(PulseDbContext db) : IExceptionEventRepository
{
    public Task<List<ExceptionEventModel>> ListByProjectAsync(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        return db.ExceptionEvents
            .AsNoTracking()
            .Where(exceptionEvent => exceptionEvent.ProjectId == projectId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        ExceptionEventModel exceptionEvent,
        CancellationToken cancellationToken)
    {
        db.ExceptionEvents.Add(exceptionEvent);
        await db.SaveChangesAsync(cancellationToken);
    }
}
