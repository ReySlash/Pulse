namespace api.src.Modules.Projects.Application.Exceptions;

public sealed class ProjectConflictException : Exception
{
    public ProjectConflictException(string message) : base(message) { }

    public ProjectConflictException(string message, Exception innerException) : base(message, innerException) { }
}
