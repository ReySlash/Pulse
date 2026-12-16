namespace api.src.Modules;

public static class SystemEndpoints
{
    public static void MapSystemEndpoints(this WebApplication app)
    {
        app.MapGet("/api/v1/health/live", () => Results.Ok(new { status = "ok" }));

        app.MapGet("/api/v1/", () => Results.Ok(new { name = "Pulse", status = "ready" }));

        app.MapGet("/api/v1/overview", () => Results.Ok(new { status = "ready" }))
            .RequireAuthorization();
    }
}
