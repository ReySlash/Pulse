namespace api.src.Modules.Projects.Application.Queries;

public sealed record GetProjectQuery(Guid ProjectId);

public sealed record ListProjectsQuery(bool IncludeArchived = true);
