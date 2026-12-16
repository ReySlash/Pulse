namespace api.src.Modules.Projects.Exceptions;

public sealed class DuplicateProjectSlugException(string slug, Exception innerException)
    : Exception($"A project with slug '{slug}' already exists.", innerException);
