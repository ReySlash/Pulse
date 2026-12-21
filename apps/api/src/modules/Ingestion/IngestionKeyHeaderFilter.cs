namespace api.src.Modules.Ingestion;

public sealed class IngestionKeyHeaderFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        if (!context.HttpContext.Request.Headers.TryGetValue(
                "X-Ingestion-Key",
                out var rawKey)
            || string.IsNullOrWhiteSpace(rawKey))
        {
            return Results.Unauthorized();
        }

        return await next(context);
    }
}
