using api.src.Modules.Projects.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.src.Modules.Projects.Infrastructure.Persistence.Configurations;

public sealed class ProjectModelConfiguration : IEntityTypeConfiguration<ProjectModel>
{
    public void Configure(EntityTypeBuilder<ProjectModel> entity)
    {
        entity.ToTable("Projects", table =>
        {
            table.HasCheckConstraint("CK_Projects_SlugFormat", "\"Slug\" ~ '^[a-z0-9]+(-[a-z0-9]+)*$'");
            table.HasCheckConstraint("CK_Projects_Status", "\"Status\" IN ('Active', 'Archived')");
        });

        entity.HasKey(project => project.Id);
        entity.Property(project => project.DisplayName).HasMaxLength(200).IsRequired();
        entity.Property(project => project.Slug).HasMaxLength(100).IsRequired();
        entity.Property(project => project.ProductionHealthUrl).HasMaxLength(2048).IsRequired();
        entity.Property(project => project.Status).HasMaxLength(32).IsRequired();
        entity.Property(project => project.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
        entity.Property(project => project.UpdatedAt).HasColumnType("timestamp with time zone").IsRequired();
        entity.HasIndex(project => project.Slug).IsUnique();
    }
}
