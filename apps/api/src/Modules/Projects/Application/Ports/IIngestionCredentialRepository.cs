using api.src.Modules.Projects.Domain.Entities;

namespace api.src.Modules.Projects.Application.Ports;

public interface IIngestionCredentialRepository
{
    Task<IngestionCredentialEntity?> GetByIdAsync(Guid credentialId, CancellationToken cancellationToken = default);
    Task<bool> HasActiveProductionCredentialAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task AddAsync(IngestionCredentialEntity credential, CancellationToken cancellationToken = default);
    void Update(IngestionCredentialEntity credential);
    Task ReplaceAsync(IngestionCredentialEntity current, IngestionCredentialEntity replacement, CancellationToken cancellationToken = default);
}
