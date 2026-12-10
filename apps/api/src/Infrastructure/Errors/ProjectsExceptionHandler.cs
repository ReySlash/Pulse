using api.src.Modules.Projects.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Infrastructure.Errors;

public sealed class ProjectsExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<ProjectsExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var mapping = exception switch
        {
            ProjectNotFoundException => new ExceptionMapping(StatusCodes.Status404NotFound, "Project not found", "project-not-found", exception.Message),
            CredentialNotFoundException => new ExceptionMapping(StatusCodes.Status404NotFound, "Credential not found", "credential-not-found", exception.Message),
            DuplicateProjectSlugException => new ExceptionMapping(StatusCodes.Status409Conflict, "Project conflict", "project-conflict", exception.Message),
            ProjectConflictException => new ExceptionMapping(StatusCodes.Status409Conflict, "Project conflict", "project-conflict", exception.Message),
            ArchivedProjectException => new ExceptionMapping(StatusCodes.Status409Conflict, "Archived project", "archived-project", exception.Message),
            ActiveProductionCredentialExistsException => new ExceptionMapping(StatusCodes.Status409Conflict, "Credential conflict", "credential-conflict", exception.Message),
            InvalidOperationException => new ExceptionMapping(StatusCodes.Status409Conflict, "Project operation conflict", "project-operation-conflict", exception.Message),
            ArgumentException => new ExceptionMapping(StatusCodes.Status400BadRequest, "Validation failed", "validation-error", exception.Message),
            _ => new ExceptionMapping(StatusCodes.Status500InternalServerError, "Server error", "server-error", "An unexpected error occurred.")
        };

        if (mapping.StatusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing {Path}.", httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = mapping.StatusCode;
        var details = new ProblemDetails
        {
            Type = $"https://pulse/errors/{mapping.Type}",
            Title = mapping.Title,
            Status = mapping.StatusCode,
            Detail = mapping.Detail,
            Instance = httpContext.Request.Path
        };
        details.Extensions["traceId"] = httpContext.TraceIdentifier;

        await problemDetails.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = details,
            Exception = exception
        });
        return true;
    }

    private sealed record ExceptionMapping(int StatusCode, string Title, string Type, string Detail);
}
