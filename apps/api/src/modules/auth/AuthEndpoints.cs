using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace api.src.modules.auth;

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
        // Get owner credentials from configuration
        var ownerEmail = configuration["Owner:Email"];
        var ownerPassword = configuration["Owner:Password"];

        // Validate credentials
        if (request.Email != ownerEmail || request.Password != ownerPassword)
        {
            return Results.Unauthorized();
        }

        // Create identity
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, ownerEmail)], // Add name claim
            CookieAuthenticationDefaults.AuthenticationScheme); // Use default scheme

        // Sign in the user
        await context.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme, // Use default scheme
            new ClaimsPrincipal(identity)); // Use the identity we created

        return Results.Ok();
    }
}

public record SignInRequest(string Email, string Password);
