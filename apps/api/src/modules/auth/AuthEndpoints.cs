using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/auth");
        group.MapPost("/sign-in", SignIn);
        return endpoints;
    }

    private static async Task<IResult> SignIn(
        SignInRequest request,
        HttpContext context,
        IConfiguration configuration)
    {
        var ownerEmail = configuration["Owner:Email"];
        var ownerPassword = configuration["Owner:Password"];

        if (request.Email != ownerEmail || request.Password != ownerPassword)
        {
            return Results.Unauthorized();
        }

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, ownerEmail)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return Results.Ok();
    }
}

public record SignInRequest(string Email, string Password);
