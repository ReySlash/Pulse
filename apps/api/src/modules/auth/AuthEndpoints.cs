using api.src.Modules.Auth.Entities;


namespace api.src.Modules.Auth;

public static class AuthController
{
    private const string BaseRoute = "/api/v1/auth";
    private static readonly HashSet<string> AllowList = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/v1/auth/login",
        "/api/v1/auth/register",
    };

    public static void MapAuthController(this WebApplication app)
    {
        var authGroup = app.MapGroup(BaseRoute);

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
