using api.src.Modules.Projects.DTOs;
using api.src.Modules.Projects.Exceptions;
using api.src.Modules.Projects.Services;

namespace api.src.Modules.Projects;

public static class ProjectEndpoints
{
    public static void MapProjectEndpoints(this WebApplication app)
    {
        // GET - LIST PROJECTS
        app.MapGet("/api/v1/projects", async (
            IProjectService service,
            CancellationToken cancellationToken) =>
        {
            var projects = await service.ListAsync(cancellationToken);

            return Results.Ok(new
            {
                status = "ready",
                projects = projects.Select(project => new
                {
                    project.Id,
                    project.Name,
                    project.Slug,
                    project.Environment,
                    project.HealthUrl,
                }),
            });
        }).RequireAuthorization();

        // Get Project's Availability by id
        app.MapGet(
            "/api/v1/projects/{projectId:guid}/availability",
            async (
                Guid projectId,
                IProjectService service,
                CancellationToken cancellationToken) =>
            {
                var availability = await service.GetAvailabilityAsync(
                    projectId,
                    cancellationToken);

                return availability is null
                    ? Results.NotFound()
                    : Results.Ok(availability);
            }).RequireAuthorization();

        // Get Project's Metrics by id
        app.MapGet(
            "/api/v1/projects/{projectId:guid}/metrics",
            async (
                Guid projectId,
                string range,
                IProjectMetricsService service,
                CancellationToken cancellationToken) =>
            {
                var metrics = await service.GetAsync(
                    projectId,
                    range,
                    cancellationToken);

                if (metrics is null)
                {
                    return Results.BadRequest(new { error = "Unsupported metrics range." });
                }

                return Results.Ok(new
                {
                    requestVolume = metrics.RequestVolume,
                    errorRate = metrics.ErrorRate,
                    p95Duration = metrics.P95Duration,
                });
            }).RequireAuthorization();

        // Get Project's Exceptions by id
        app.MapGet(
            "/api/v1/projects/{projectId:guid}/exceptions",
            async (
                Guid projectId,
                IExceptionService service,
                CancellationToken cancellationToken) =>
            {
                var groups = await service.ListGroupsAsync(
                    projectId,
                    cancellationToken);

                return Results.Ok(new { groups });
            }).RequireAuthorization();
            
        // Get Project's Exception Group Details by id
        app.MapGet(
            "/api/v1/projects/{projectId:guid}/exceptions/{groupId}",
            async (
                Guid projectId,
                string groupId,
                IExceptionService service,
                CancellationToken cancellationToken) =>
            {
                var details = await service.GetGroupDetailsAsync(
                    projectId,
                    groupId,
                    cancellationToken);

                return details is null
                    ? Results.NotFound()
                    : Results.Ok(details);
            }).RequireAuthorization();

        // Rotate Project's Ingestion Key
        app.MapPost(
            "/api/v1/projects/{projectId:guid}/ingestion-key/rotate",
            async (
                Guid projectId,
                IProjectService service,
                CancellationToken cancellationToken) =>
            {
                var rotation = await service.RotateIngestionKeyAsync(
                    projectId,
                    cancellationToken);

                return rotation is null
                    ? Results.NotFound()
                    : Results.Ok(new { ingestionKey = rotation });
            }).RequireAuthorization();

        // POST - Create Project
        app.MapPost("/api/v1/projects", async (
            RegisterProjectRequestDto request,
            IProjectService service,
            CancellationToken cancellationToken) =>
        {
            ProjectRegistrationResult registration;
            try
            {
                registration = await service.RegisterAsync(request, cancellationToken);
            }
            catch (InvalidProjectSlugException)
            {
                return Results.BadRequest(new { error = "A valid project slug is required." });
            }
            catch (InvalidHealthUrlException)
            {
                return Results.BadRequest(new { error = "The health URL must be an absolute HTTPS URL." });
            }
            catch (DuplicateProjectSlugException)
            {
                return Results.Conflict(new { error = "A project with this slug already exists." });
            }

            return Results.Created(
                $"/api/v1/projects/{registration.Project.Id}",
                new RegisterProjectResponseDto(
                    registration.Project.Id,
                    registration.Project.Name,
                    registration.Project.Slug,
                    registration.Project.Environment,
                    registration.Project.HealthUrl,
                    registration.IngestionKey));
        }).RequireAuthorization();
    }
}
