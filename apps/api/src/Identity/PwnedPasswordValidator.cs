using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace api.src.Identity;

public sealed class PwnedPasswordValidator(
    IHttpClientFactory httpClientFactory,
    ILogger<PwnedPasswordValidator> logger) : IPasswordValidator<ApplicationUser>
{
    public async Task<IdentityResult> ValidateAsync(
        UserManager<ApplicationUser> manager,
        ApplicationUser user,
        string? password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return IdentityResult.Success;
        }

        var hash = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(password)));
        var prefix = hash[..5];
        var suffix = hash[5..];

        try
        {
            var client = httpClientFactory.CreateClient("PwnedPasswords");
            using var response = await client.GetAsync($"range/{prefix}");
            response.EnsureSuccessStatusCode();

            await using var responseStream = await response.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(responseStream, Encoding.UTF8);

            while (await reader.ReadLineAsync() is { } line)
            {
                var separator = line.IndexOf(':');
                if (separator <= 0)
                {
                    continue;
                }

                if (line[..separator].Equals(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    return IdentityResult.Failed(new IdentityError
                    {
                        Code = "PasswordBreached",
                        Description = "Choose a password that has not appeared in a known data breach."
                    });
                }
            }

            return IdentityResult.Success;
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Breached-password screening could not be completed.");
            return ScreeningUnavailable();
        }
        catch (TaskCanceledException exception)
        {
            logger.LogWarning(exception, "Breached-password screening timed out.");
            return ScreeningUnavailable();
        }
    }

    private static IdentityResult ScreeningUnavailable() => IdentityResult.Failed(new IdentityError
    {
        Code = "PasswordScreeningUnavailable",
        Description = "Password screening is temporarily unavailable. Try again later."
    });
}
