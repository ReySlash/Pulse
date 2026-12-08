using api.src.Modules.Projects.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.src.Modules.Projects.Infrastructure.Persistence.Configurations;

public sealed class IngestionCredentialModelConfiguration : IEntityTypeConfiguration<IngestionCredentialModel>
{
    public void Configure(EntityTypeBuilder<IngestionCredentialModel> entity)
    {
        entity.ToTable("IngestionCredentials", table =>
        {
            table.HasCheckConstraint("CK_IngestionCredentials_Environment", "\"Environment\" IN ('Production', 'Staging')");
            table.HasCheckConstraint("CK_IngestionCredentials_KeyHash", "octet_length(\"KeyHash\") = 32");
            table.HasCheckConstraint("CK_IngestionCredentials_RevokedAt", "\"RevokedAt\" IS NULL OR \"RevokedAt\" >= \"CreatedAt\"");
        });

        entity.HasKey(credential => credential.Id);
        entity.Property(credential => credential.Environment).HasMaxLength(32).IsRequired();
        entity.Property(credential => credential.KeyPrefix).HasMaxLength(64).IsRequired();
        entity.Property(credential => credential.KeyHash).HasColumnType("bytea").IsRequired();
        entity.Property(credential => credential.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
        entity.Property(credential => credential.RevokedAt).HasColumnType("timestamp with time zone");

        entity.HasIndex(credential => new { credential.ProjectId, credential.Environment, credential.KeyPrefix });
        entity.HasIndex(credential => new { credential.ProjectId, credential.Id }).IsUnique();
        entity.HasIndex(credential => new { credential.ProjectId, credential.Environment })
            .IsUnique()
            .HasFilter("\"RevokedAt\" IS NULL AND \"Environment\" = 'Production'");

        entity.HasOne(credential => credential.Project)
            .WithMany(project => project.IngestionCredentials)
            .HasForeignKey(credential => credential.ProjectId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(credential => credential.ReplacedByCredential)
            .WithMany(credential => credential.ReplacedCredentials)
            .HasForeignKey(credential => new { credential.ProjectId, credential.ReplacedByCredentialId })
            .HasPrincipalKey(credential => new { credential.ProjectId, credential.Id })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
