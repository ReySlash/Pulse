namespace api.src.Modules.Projects.Services;

public interface IExceptionService
{
    Task<IReadOnlyList<ExceptionGroup>> ListGroupsAsync(
        Guid projectId,
        CancellationToken cancellationToken);

    Task<ExceptionGroupDetails?> GetGroupDetailsAsync(
        Guid projectId,
        string groupId,
        CancellationToken cancellationToken);
}
