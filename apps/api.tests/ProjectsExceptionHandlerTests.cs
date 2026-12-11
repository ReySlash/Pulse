using api.src.Infrastructure.Errors;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using System.Data.Common;
using Xunit;

namespace api.tests;

public sealed class ProjectsExceptionHandlerTests
{
    [Fact]
    public async Task Unexpected_exception_returns_generic_problem_details_without_internal_message()
    {
        // Arrange
        var problemDetails = new RecordingProblemDetailsService();
        var handler = new ProjectsExceptionHandler(problemDetails, NullLogger<ProjectsExceptionHandler>.Instance);
        var context = new DefaultHttpContext();
        context.TraceIdentifier = "trace-123";
        context.Request.Path = "/api/projects";
        var exception = new InvalidDataException("sensitive internal detail");

        // Act
        var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        Assert.NotNull(problemDetails.Context);
        Assert.Equal("Server error", problemDetails.Context!.ProblemDetails.Title);
        Assert.Equal("An unexpected error occurred.", problemDetails.Context.ProblemDetails.Detail);
        Assert.DoesNotContain("sensitive internal detail", problemDetails.Context.ProblemDetails.Detail, StringComparison.Ordinal);
        Assert.Equal("trace-123", problemDetails.Context.ProblemDetails.Extensions["traceId"]);
    }

    [Fact]
    public async Task Database_failure_returns_service_unavailable_problem_details()
    {
        // Arrange
        var problemDetails = new RecordingProblemDetailsService();
        var handler = new ProjectsExceptionHandler(problemDetails, NullLogger<ProjectsExceptionHandler>.Instance);
        var context = new DefaultHttpContext();
        context.TraceIdentifier = "trace-db-123";
        context.Request.Path = "/api/projects";
        var exception = new TestDatabaseException("database connection details");

        // Act
        var handled = await handler.TryHandleAsync(context, exception, CancellationToken.None);

        // Assert
        Assert.True(handled);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, context.Response.StatusCode);
        Assert.NotNull(problemDetails.Context);
        Assert.Equal("Database unavailable", problemDetails.Context!.ProblemDetails.Title);
        Assert.Equal("https://pulse/errors/database-unavailable", problemDetails.Context.ProblemDetails.Type);
        Assert.Equal("The service is temporarily unavailable.", problemDetails.Context.ProblemDetails.Detail);
        Assert.DoesNotContain("database connection details", problemDetails.Context.ProblemDetails.Detail, StringComparison.Ordinal);
    }

    private sealed class RecordingProblemDetailsService : IProblemDetailsService
    {
        public ProblemDetailsContext? Context { get; private set; }

        public ValueTask WriteAsync(ProblemDetailsContext context)
        {
            Context = context;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class TestDatabaseException(string message) : DbException(message);
}
