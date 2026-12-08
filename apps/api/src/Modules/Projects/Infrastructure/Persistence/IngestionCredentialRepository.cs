using api.src.Infrastructure.Persistence;
using api.src.Modules.Projects.Application.Ports;
using api.src.Modules.Projects.Domain.Entities;
using api.src.Modules.Projects.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;

namespace api.src.Modules.Projects.Infrastructure.Persistence;

public sealed class IngestionCredentialRepository(PulseDbContext db) : IIngestionCredentialRepository
{
    public async Task<IngestionCredentialEntity?> GetByIdAsync(Guid credentialId, CancellationToken cancellationToken = default)
    {
        var model = await db.IngestionCredentials.AsNoTracking().SingleOrDefaultAsync(credential => credential.Id == credentialId, cancellationToken);
        return model is null ? null : ToEntity(model);
    }

    public Task<bool> HasActiveProductionCredentialAsync(Guid projectId, CancellationToken cancellationToken = default) =>
        db.IngestionCredentials.AnyAsync(credential => credential.ProjectId == projectId && credential.Environment == "Production" && credential.RevokedAt == null, cancellationToken);

    public Task AddAsync(IngestionCredentialEntity credential, CancellationToken cancellationToken = default)
    {
        db.IngestionCredentials.Add(ToModel(credential));
        return Task.CompletedTask;
    }

    public void Update(IngestionCredentialEntity credential) => db.IngestionCredentials.Update(ToModel(credential));

    public async Task ReplaceAsync(IngestionCredentialEntity current, IngestionCredentialEntity replacement, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var currentModel = ToModel(current);
        currentModel.ReplacedByCredentialId = null;
        db.IngestionCredentials.Update(currentModel);
        await db.SaveChangesAsync(cancellationToken);
        db.IngestionCredentials.Add(ToModel(replacement));
        await db.SaveChangesAsync(cancellationToken);
        currentModel.ReplacedByCredentialId = current.ReplacedByCredentialId;
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static IngestionCredentialEntity ToEntity(IngestionCredentialModel model) => IngestionCredentialEntity.Rehydrate(
        model.Id, model.ProjectId, Enum.Parse<IngestionEnvironment>(model.Environment), model.KeyPrefix,
        model.KeyHash, model.CreatedAt, model.RevokedAt, model.ReplacedByCredentialId);

    private static IngestionCredentialModel ToModel(IngestionCredentialEntity entity) => new()
    {
        Id = entity.Id,
        ProjectId = entity.ProjectId,
        Environment = entity.Environment.ToString(),
        KeyPrefix = entity.KeyPrefix.Value,
        KeyHash = entity.KeyHash.Bytes.ToArray(),
        CreatedAt = entity.CreatedAt,
        RevokedAt = entity.RevokedAt,
        ReplacedByCredentialId = entity.ReplacedByCredentialId
    };
}
