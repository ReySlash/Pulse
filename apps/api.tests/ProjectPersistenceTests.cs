using api.src.Infrastructure.Persistence;
using api.src.Modules.Projects.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace api.tests;

[Collection("identity-api")]
public sealed class ProjectPersistenceTests(IdentityApiFixture fixture)
{
    [Fact]
    public async Task Migration_creates_project_and_credential_tables()
    {
        using var scope = fixture.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PulseDbContext>();

        Assert.True(await db.Database.CanConnectAsync());
        await db.Database.ExecuteSqlRawAsync("SELECT 1 FROM \"Projects\" LIMIT 1");
        await db.Database.ExecuteSqlRawAsync("SELECT 1 FROM \"IngestionCredentials\" LIMIT 1");
    }

    [Fact]
    public async Task Project_and_credential_history_persist_without_raw_secret()
    {
        var now = DateTimeOffset.UtcNow;
        var project = new ProjectModel { Id = Guid.NewGuid(), DisplayName = "Kinetiq", Slug = $"kinetiq-{Guid.NewGuid():N}", ProductionHealthUrl = "https://kinetiq.example/health", Status = "Active", CreatedAt = now, UpdatedAt = now };
        var oldCredential = new IngestionCredentialModel { Id = Guid.NewGuid(), ProjectId = project.Id, Environment = "Production", KeyPrefix = "pulse_old", KeyHash = new byte[32], CreatedAt = now };
        var replacement = new IngestionCredentialModel { Id = Guid.NewGuid(), ProjectId = project.Id, Environment = "Production", KeyPrefix = "pulse_new", KeyHash = new byte[32], CreatedAt = now.AddSeconds(1) };
        oldCredential.RevokedAt = now.AddSeconds(2);
        oldCredential.ReplacedByCredentialId = replacement.Id;

        using (var scope = fixture.Factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PulseDbContext>();
            db.Projects.Add(project);
            db.IngestionCredentials.AddRange(oldCredential, replacement);
            await db.SaveChangesAsync();
        }

        using var verificationScope = fixture.Factory.Services.CreateScope();
        var verificationDb = verificationScope.ServiceProvider.GetRequiredService<PulseDbContext>();
        var persistedProject = await verificationDb.Projects
            .Include(item => item.IngestionCredentials)
            .SingleAsync(item => item.Id == project.Id);

        Assert.Equal(project.Id, persistedProject.Id);
        Assert.Equal(2, persistedProject.IngestionCredentials.Count);
        Assert.Equal(replacement.Id, persistedProject.IngestionCredentials.Single(item => item.Id == oldCredential.Id).ReplacedByCredentialId);
        Assert.DoesNotContain(verificationDb.Model.FindEntityType(typeof(IngestionCredentialModel))!.GetProperties(), property => property.Name.Contains("Secret", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Database_rejects_duplicate_active_production_credentials()
    {
        var now = DateTimeOffset.UtcNow;
        var project = new ProjectModel { Id = Guid.NewGuid(), DisplayName = "Kinetiq", Slug = $"kinetiq-{Guid.NewGuid():N}", ProductionHealthUrl = "https://kinetiq.example/health", Status = "Active", CreatedAt = now, UpdatedAt = now };
        var first = new IngestionCredentialModel { Id = Guid.NewGuid(), ProjectId = project.Id, Environment = "Production", KeyPrefix = "pulse_first", KeyHash = new byte[32], CreatedAt = now };
        var second = new IngestionCredentialModel { Id = Guid.NewGuid(), ProjectId = project.Id, Environment = "Production", KeyPrefix = "pulse_second", KeyHash = new byte[32], CreatedAt = now.AddSeconds(1) };

        using var scope = fixture.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PulseDbContext>();
        db.Projects.Add(project);
        db.IngestionCredentials.Add(first);
        await db.SaveChangesAsync();
        db.IngestionCredentials.Add(second);

        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }
}
