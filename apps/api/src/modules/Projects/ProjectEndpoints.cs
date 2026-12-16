using api.src.Modules.Projects.DTOs;
using api.src.Modules.Projects.Exceptions;
using api.src.Modules.Projects.Services;
using api.src.Modules.Projects.ValueObjects;

namespace api.src.Modules.Projects;

public static class ProjectEndpoints
{
    public static void MapProjectEndpoints(this WebApplication app)
    {
        // GET - LIST PROJECTS
        app.MapGet("/api/v1/projects", async (
            ProjectService service,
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

        // POST - REGISTER PROJECT
        app.MapPost("/api/v1/projects", async (
            RegisterProjectRequest request,
            ProjectService service,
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
                new RegisterProjectResponse(
                    registration.Project.Id,
                    registration.Project.Name,
                    registration.Project.Slug,
                    registration.Project.Environment,
                    registration.Project.HealthUrl,
                    registration.IngestionKey));
        }).RequireAuthorization();
    }
}
