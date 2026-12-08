using api.src.Identity;
using api.src.Modules.Projects.Infrastructure.Persistence.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.src.Infrastructure.Persistence;

public sealed class PulseDbContext(DbContextOptions<PulseDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<ProjectModel> Projects => Set<ProjectModel>();
    public DbSet<IngestionCredentialModel> IngestionCredentials => Set<IngestionCredentialModel>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(PulseDbContext).Assembly);
    }
}
