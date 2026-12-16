using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using api.src.Modules.Auth.Entities;
using api.src.Modules.Projects.Entities;

namespace api.src.Infrastructure.Persistence;

public sealed class PulseDbContext(DbContextOptions<PulseDbContext> options)
    : IdentityDbContext<UserModel>(options)
{
    public DbSet<ProjectModel> Projects => Set<ProjectModel>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ProjectModel>(entity =>
        {
            entity.HasKey(project => project.Id);
            entity.Property(project => project.Name).HasMaxLength(200).IsRequired();
            entity.Property(project => project.Slug).HasMaxLength(255).IsRequired();
            entity.Property(project => project.Environment).HasMaxLength(50).IsRequired();
            entity.Property(project => project.HealthUrl).HasMaxLength(2048).IsRequired();
            entity.Property(project => project.IngestionKeyHash).HasMaxLength(256).IsRequired();
            entity.Property(project => project.CreatedAt).IsRequired();
            entity.HasIndex(project => project.Slug).IsUnique();
        });
    }
}
