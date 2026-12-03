using api.src.Identity;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.src.Auth;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(
    IAntiforgery antiforgery,
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager,
    SignInRateLimiter signInRateLimiter) : ControllerBase
{
    [HttpGet("csrf")]
    [AllowAnonymous]
    public IActionResult GetCsrfToken()
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        Response.Headers.CacheControl = "no-store";
        return Ok(new { token = tokens.RequestToken });
    }

    [HttpPost("sign-in")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignIn(SignInRequest request)
    {
        var email = request.Email?.Trim();
        var remoteIp = HttpContext.Connection.RemoteIpAddress;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(request.Password))
        {
            return Unauthorized(new { error = "Invalid credentials." });
        }

        if (signInRateLimiter.IsBlocked(email, remoteIp))
        {
            Response.Headers.RetryAfter = "900";
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new { error = "Too many sign-in attempts. Try again later." });
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            signInRateLimiter.RecordFailure(email, remoteIp);
            return Unauthorized(new { error = "Invalid credentials." });
        }

        var result = await signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            signInRateLimiter.Reset(email, remoteIp);
            await signInManager.SignInAsync(user, isPersistent: false);
            return NoContent();
        }

        signInRateLimiter.RecordFailure(email, remoteIp);

        if (result.IsLockedOut || signInRateLimiter.IsBlocked(email, remoteIp))
        {
            Response.Headers.RetryAfter = "900";
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new { error = "Too many sign-in attempts. Try again later." });
        }

        return Unauthorized(new { error = "Invalid credentials." });
    }

    [HttpPost("sign-out")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SignOutAsync()
    {
        await signInManager.SignOutAsync();
        return NoContent();
    }

    public sealed record SignInRequest(string? Email, string? Password);
}
