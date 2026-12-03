using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace api.src.Identity;

public sealed class OwnerProvisioningHostedService(
    IServiceScopeFactory scopeFactory,
    IOptions<OwnerProvisioningOptions> options,
    ILogger<OwnerProvisioningHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var email = options.Value.Email?.Trim();
        var password = options.Value.Password;

        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation("Owner provisioning skipped because no owner credentials were supplied.");
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
        {
            throw new InvalidOperationException(
                "Owner provisioning requires both OwnerProvisioning:Email and OwnerProvisioning:Password.");
        }

        using var scope = scopeFactory.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var userCount = await userManager.Users.CountAsync(cancellationToken);

        if (userCount > 1)
        {
            throw new InvalidOperationException("Pulse supports exactly one owner account.");
        }

        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser is not null)
        {
            logger.LogInformation("Owner provisioning skipped because the configured owner already exists.");
            return;
        }

        if (userCount == 1)
        {
            throw new InvalidOperationException(
                "An owner account already exists with a different email address.");
        }

        var owner = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            LockoutEnabled = true
        };

        var result = await userManager.CreateAsync(owner, password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(error => error.Code));
            throw new InvalidOperationException($"Owner provisioning failed: {errors}");
        }

        logger.LogInformation("Provisioned the Pulse owner account.");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
