using api.src.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace api.src.Identity;

public static class OwnerRecoveryCommand
{
    public static async Task<int> RunAsync(string[] args)
    {
        string? email = ReadOption(args, "--email");
        if (string.IsNullOrWhiteSpace(email))
        {
            Console.Error.WriteLine("Usage: recover-owner --email <owner-email>");
            return 2;
        }

        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);
        builder.Services.AddDbContext<PulseDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
        builder.Services.AddHttpClient("PwnedPasswords", client =>
        {
            client.BaseAddress = new Uri("https://api.pwnedpasswords.com/");
            client.Timeout = TimeSpan.FromSeconds(2);
        });
        builder.Services.AddScoped<IPasswordValidator<ApplicationUser>, PwnedPasswordValidator>();
        builder.Services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 12;
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.User.RequireUniqueEmail = true;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        }).AddEntityFrameworkStores<PulseDbContext>();

        using IHost host = builder.Build();
        await using AsyncServiceScope scope = host.Services.CreateAsyncScope();
        UserManager<ApplicationUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        ApplicationUser? user = await userManager.FindByEmailAsync(email.Trim());

        if (user is null)
        {
            Console.Error.WriteLine("Owner account was not found.");
            return 1;
        }

        string password = ReadHidden("New owner password: ");
        string confirmation = ReadHidden("Confirm new owner password: ");
        Console.WriteLine();

        if (!string.Equals(password, confirmation, StringComparison.Ordinal))
        {
            Console.Error.WriteLine("Passwords did not match.");
            return 1;
        }

        string token = await userManager.GeneratePasswordResetTokenAsync(user);
        IdentityResult result = await userManager.ResetPasswordAsync(user, token, password);
        if (!result.Succeeded)
        {
            Console.Error.WriteLine("Owner password recovery failed: " + string.Join(", ", result.Errors.Select(error => error.Code)));
            return 1;
        }

        await userManager.ResetAccessFailedCountAsync(user);
        await userManager.SetLockoutEndDateAsync(user, null);
        await userManager.UpdateSecurityStampAsync(user);

        Console.WriteLine("Owner password recovery completed.");
        return 0;
    }

    private static string? ReadOption(string[] args, string option)
    {
        var index = Array.FindIndex(args, argument => argument.Equals(option, StringComparison.OrdinalIgnoreCase));
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }

    private static string ReadHidden(string prompt)
    {
        Console.Write(prompt);
        var characters = new List<char>();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                break;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (characters.Count > 0)
                {
                    characters.RemoveAt(characters.Count - 1);
                }

                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                characters.Add(key.KeyChar);
            }
        }

        return new string([.. characters]);
    }
}
