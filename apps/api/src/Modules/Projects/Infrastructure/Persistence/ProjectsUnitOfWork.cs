using api.src.Infrastructure.Persistence;
using api.src.Modules.Projects.Application.Exceptions;
using api.src.Modules.Projects.Application.Ports;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace api.src.Modules.Projects.Infrastructure.Persistence;

public sealed class ProjectsUnitOfWork(PulseDbContext db) : IProjectsUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException postgres &&
            postgres.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new ProjectConflictException("The project or credential operation conflicts with an existing unique record.", exception);
        }
    }
}
