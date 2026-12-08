using System.Net.Http.Json;
using api.src.Identity;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;
using Xunit;

namespace api.tests;

public sealed class IdentityApiFixture : IAsyncLifetime
{
    private const string OwnerEmail = "owner@example.com";
    public const string OwnerPassword = "test-owner-password-123";
    public const string PreviewOrigin = "https://pulse-preview.vercel.app";

    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder("postgres:18.4-alpine3.24")
        .WithDatabase("pulse_tests")
        .WithUsername("pulse")
        .WithPassword("pulse-test-password")
        .Build();

    public WebApplicationFactory<Program> Factory { get; private set; } = null!;
    public ManualTimeProvider Clock { get; } = new(DateTimeOffset.UtcNow);

    public async Task InitializeAsync()
    {
        await postgres.StartAsync();
        Factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:DefaultConnection", postgres.GetConnectionString());
            builder.UseSetting("OwnerProvisioning:Email", string.Empty);
            builder.UseSetting("OwnerProvisioning:Password", string.Empty);
            builder.UseSetting("ReverseProxy:TerminatesTls", "true");
            builder.UseSetting("IngestionCredentials:HmacKeyBase64", Convert.ToBase64String(new byte[32]));
            builder.UseSetting("Cors:AllowedOrigins:0", "https://pulse.reyslash.com");
            builder.UseSetting("Cors:AllowedOrigins:1", PreviewOrigin);
            builder.ConfigureServices(services =>
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton<TimeProvider>(Clock);
                using var provider = services.BuildServiceProvider();
                using var scope = provider.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<api.src.Infrastructure.Persistence.PulseDbContext>();
                db.Database.Migrate();

                if (db.Users.Any())
                {
                    return;
                }

                var hasher = new PasswordHasher<ApplicationUser>();
                db.Users.Add(new ApplicationUser
                {
                    Id = Guid.NewGuid().ToString("N"),
                    UserName = OwnerEmail,
                    NormalizedUserName = OwnerEmail.ToUpperInvariant(),
                    Email = OwnerEmail,
                    NormalizedEmail = OwnerEmail.ToUpperInvariant(),
                    EmailConfirmed = true,
                    PasswordHash = hasher.HashPassword(null!, OwnerPassword),
                    SecurityStamp = Guid.NewGuid().ToString("N"),
                    ConcurrencyStamp = Guid.NewGuid().ToString("N"),
                    LockoutEnabled = true
                });
                db.SaveChanges();
            });
        });

        _ = Factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        Factory.Dispose();
        await postgres.DisposeAsync();
    }

    public HttpClient CreateClient(string? origin = null)
    {
        ResetRateLimits();
        var client = Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        });

        if (origin is not null)
        {
            client.DefaultRequestHeaders.Add("Origin", origin);
        }

        return client;
    }

    private void ResetRateLimits()
    {
        using var scope = Factory.Services.CreateScope();
        var limiter = scope.ServiceProvider.GetRequiredService<SignInRateLimiter>();
        limiter.Reset("owner@example.com", null);
        limiter.Reset("unknown@example.com", null);

        var db = scope.ServiceProvider.GetRequiredService<api.src.Infrastructure.Persistence.PulseDbContext>();
        var owner = db.Users.Single(user => user.Email == "owner@example.com");
        owner.AccessFailedCount = 0;
        owner.LockoutEnd = null;
        db.SaveChanges();
    }

    public static async Task<(HttpResponseMessage Response, string Token)> BootstrapCsrfAsync(HttpClient client)
    {
        var response = await client.GetAsync("/api/auth/csrf");
        var body = await response.Content.ReadFromJsonAsync<CsrfResponse>();
        return (response, body!.Token);
    }

    public static void AddCsrf(HttpRequestMessage request, string token) =>
        request.Headers.Add("X-CSRF-TOKEN", token);

    public sealed record CsrfResponse(string Token);
}

public sealed class ManualTimeProvider(DateTimeOffset now) : TimeProvider
{
    private DateTimeOffset now = now;

    public override DateTimeOffset GetUtcNow() => now;

    public void Advance(TimeSpan amount) => now = now.Add(amount);
}

[CollectionDefinition("identity-api")]
public sealed class IdentityApiCollection : ICollectionFixture<IdentityApiFixture>
{
}
