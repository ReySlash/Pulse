using api.src.Modules.Auth.Entities;


namespace api.src.Modules.Auth;

public static class AuthController
{
    private const string BaseRoute = "/api/v1/auth";
    private static readonly HashSet<string> AllowList = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/v1/auth/login",
    };

    public static void MapAuthController(this WebApplication app)
    {
        var authGroup = app.MapGroup(BaseRoute);

        // Session endpoint - returns authentication status
        authGroup.MapGet("/session", (HttpContext context) =>
                Results.Ok(new { authenticated = context.User.Identity?.IsAuthenticated is true }))
            .RequireAuthorization();

        authGroup.MapIdentityApi<UserModel>().AddEndpointFilter(async (context, next) =>
        {
            var request = context.HttpContext.Request;
            if (!HttpMethods.IsPost(request.Method) ||
                !AllowList.Contains(request.Path.Value ?? string.Empty))
            {
                return Results.NotFound();
            }

            return await next(context);
        });
    }
}
