using api.src.Modules.Projects.Domain.ValueObjects;

namespace api.src.Modules.Projects.Domain.Entities;

public sealed class IngestionCredentialEntity
{
    private IngestionCredentialEntity(
        Guid projectId,
        IngestionEnvironment environment,
        string keyPrefix,
        byte[] keyHash,
        DateTimeOffset createdAt
        )
    {
        Id = Guid.NewGuid();
        ProjectId = projectId;
        Environment = environment;
        KeyPrefix = CredentialKeyPrefix.Create(keyPrefix);
        KeyHash = CredentialKeyHash.Create(keyHash);
        CreatedAt = createdAt.ToUniversalTime();
    }

    public Guid Id { get; private set; }
    public Guid ProjectId { get; }
    public IngestionEnvironment Environment { get; }
    public CredentialKeyPrefix KeyPrefix { get; }
    public CredentialKeyHash KeyHash { get; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public Guid? ReplacedByCredentialId { get; private set; }

    public static IngestionCredentialEntity Create(
        Guid projectId,
        IngestionEnvironment environment,
        string keyPrefix,
        byte[] keyHash,
        DateTimeOffset createdAt
    ) =>
        new(projectId, environment, keyPrefix, keyHash, createdAt);

    internal static IngestionCredentialEntity Rehydrate(
        Guid id,
        Guid projectId,
        IngestionEnvironment environment,
        string keyPrefix,
        byte[] keyHash,
        DateTimeOffset createdAt,
        DateTimeOffset? revokedAt,
        Guid? replacedByCredentialId
    )
    {
        var credential = new IngestionCredentialEntity(projectId, environment, keyPrefix, keyHash, createdAt)
        {
            Id = id,
            RevokedAt = revokedAt?.ToUniversalTime(),
            ReplacedByCredentialId = replacedByCredentialId
        };
        return credential;
    }

    public void Revoke(DateTimeOffset revokedAt, IngestionCredentialEntity? replacement = null)
    {
        if (RevokedAt is not null) throw new InvalidOperationException("An ingestion credential can only be revoked once.");
        if (revokedAt.ToUniversalTime() < CreatedAt) throw new ArgumentException("Revocation cannot occur before credential creation.", nameof(revokedAt));
        if (replacement is not null && (replacement.ProjectId != ProjectId || replacement.Environment != Environment))
        {
            throw new InvalidOperationException("A credential replacement must belong to the same project and environment.");
        }

        RevokedAt = revokedAt.ToUniversalTime();
        ReplacedByCredentialId = replacement?.Id;
    }

    public void ReplaceWith(IngestionCredentialEntity replacement, DateTimeOffset revokedAt)
    {
        ArgumentNullException.ThrowIfNull(replacement);
        if (replacement.ProjectId != ProjectId || replacement.Environment != Environment)
        {
            throw new InvalidOperationException("A credential can only be replaced by a credential for the same project and environment.");
        }

        Revoke(revokedAt, replacement);
    }
}

public enum IngestionEnvironment
{
    Production = 1,
    Staging = 2
}
