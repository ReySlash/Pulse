namespace api.src.Modules.Projects.Services;

public interface IExceptionService
{
    Task<IReadOnlyList<ExceptionGroup>> ListGroupsAsync(
        Guid projectId,
        CancellationToken cancellationToken);
}
