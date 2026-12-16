using api.src.Infrastructure.Persistence;
using api.src.Modules.Projects.Entities;
using api.src.Modules.Projects.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace api.src.Modules.Projects.Repositories;

public sealed class ProjectRepository(PulseDbContext db)
{
    public Task<List<ProjectModel>> ListAsync(CancellationToken cancellationToken)
    {
        return db.Projects
            .AsNoTracking()
            .OrderBy(project => project.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(ProjectModel project, CancellationToken cancellationToken)
    {
        db.Projects.Add(project);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
            })
        {
            throw new DuplicateProjectSlugException(project.Slug, exception);
        }
    }
}
