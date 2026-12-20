using api.src.Infrastructure.Persistence;
using api.src.Modules.Auth.Entities;
using api.src.Modules.Projects.DTOs;
using api.src.Modules.Projects.Services;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace api.tests;

public sealed class ProjectRegistrationTests : IClassFixture<RunningDatabaseApiFactory>, IAsyncLifetime
{
    private readonly HttpClient client;
    private readonly RunningDatabaseApiFactory factory;

    public ProjectRegistrationTests(RunningDatabaseApiFactory factory)
    {
        this.factory = factory;
        client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });
    }

    public Task InitializeAsync()
    {
        return factory.SeedOwnerAsync();
    }

    public Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    [Fact]
    public async Task registration_generates_slug_from_project_name_when_slug_is_omitted()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var project = await response.Content.ReadFromJsonAsync<RegisterProjectResponseDto>();

        Assert.Equal($"kinetiq-{suffix}", project?.Slug);
    }

    [Fact]
    public async Task registration_rejects_a_duplicate_slug_with_conflict()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "Another Project",
                slug = "kinetiq",
                environment = "production",
                healthUrl = "https://another.example/health",
            });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task registration_accepts_a_valid_provided_slug()
    {
        var slug = $"kinetiq-production-{Guid.NewGuid():N}";

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "Kinetiq Production",
                slug,
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var project = await response.Content.ReadFromJsonAsync<RegisterProjectResponseDto>();

        Assert.Equal(slug, project?.Slug);
    }

    [Fact]
    public async Task registration_rejects_an_invalid_provided_slug()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "Another Project",
                slug = "Kinetiq Production",
                environment = "production",
                healthUrl = "https://another.example/health",
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task registration_rejects_a_slug_longer_than_255_characters()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "Another Project",
                slug = new string('a', 256),
                environment = "production",
                healthUrl = "https://another.example/health",
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task registered_kinetiq_appears_in_authenticated_overview()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.GetAsync("/api/v1/projects");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var overview = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var projects = overview!.RootElement.GetProperty("projects");

        Assert.Contains(
            projects.EnumerateArray(),
            project => project.GetProperty("slug").GetString() == "kinetiq");
    }

    [Fact]
    public async Task newly_registered_project_reports_unknown_until_first_probe()
    {
        var suffix = Guid.NewGuid().ToString("N");
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                slug = $"kinetiq-{suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);
        var project = await registration.Content.ReadFromJsonAsync<RegisterProjectResponseDto>();

        var response = await client.GetAsync(
            $"/api/v1/projects/{project!.Id}/availability");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var availability = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var root = availability!.RootElement;

        Assert.Equal("unknown", root.GetProperty("status").GetString());
        Assert.Empty(root.GetProperty("incidents").EnumerateArray());
    }

    [Fact]
    public async Task failed_or_unhealthy_probe_after_three_attempts_opens_active_incident()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Unavailable {Guid.NewGuid():N}",
                slug = $"unavailable-{Guid.NewGuid():N}",
                environment = "production",
                healthUrl = "https://127.0.0.1:1/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var project = await registration.Content.ReadFromJsonAsync<RegisterProjectResponseDto>();
        var deadline = DateTimeOffset.UtcNow.AddSeconds(5);

        while (DateTimeOffset.UtcNow < deadline)
        {
            var response = await client.GetAsync(
                $"/api/v1/projects/{project!.Id}/availability");
            using var availability = await response.Content.ReadFromJsonAsync<JsonDocument>();

            if (availability!.RootElement.GetProperty("status").GetString() == "unavailable")
            {
                Assert.NotEmpty(availability.RootElement.GetProperty("incidents").EnumerateArray());
                return;
            }

            await Task.Delay(50);
        }

        Assert.Fail("The project did not become unavailable after repeated failed probes.");
    }

    [Fact]
    public async Task registration_rejects_a_project_name_shorter_than_three_characters()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "ab",
                slug = "short-name-test",
                environment = "production",
                healthUrl = "https://short-name.example/health",
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task registration_rejects_an_invalid_health_url()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "Invalid Health URL",
                slug = "invalid-health-url",
                environment = "production",
                healthUrl = "not-a-url",
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task projects_listing_does_not_expose_ingestion_keys()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.GetAsync("/api/v1/projects");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var projectsResponse = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var projects = projectsResponse!.RootElement.GetProperty("projects");

        Assert.NotEmpty(projects.EnumerateArray());
        Assert.All(projects.EnumerateArray(), project =>
        {
            Assert.False(project.TryGetProperty("ingestionKey", out _));
            Assert.False(project.TryGetProperty("ingestionKeyHash", out _));
        });
    }

    [Fact]
    public async Task registration_rejects_an_http_health_url()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "HTTP Health URL",
                slug = "http-health-url",
                environment = "production",
                healthUrl = "http://health.example/health",
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ingestion_accepts_a_valid_request_event_for_registered_project()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var registeredProject = await registration.Content
            .ReadFromJsonAsync<RegisterProjectKeyResponseDto>();

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/requests")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                routeTemplate = "/orders/:id",
                statusCode = 200,
                durationMs = 42,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", registeredProject!.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }

    [Fact]
    public async Task ingestion_rejects_an_invalid_or_malformed_request_event()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var registeredProject = await registration.Content
            .ReadFromJsonAsync<RegisterProjectKeyResponseDto>();

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/requests")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                routeTemplate = "/orders/:id",
                statusCode = 200,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", registeredProject!.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ingestion_rejects_an_environment_longer_than_fifty_characters()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var registeredProject = await registration.Content
            .ReadFromJsonAsync<RegisterProjectKeyResponseDto>();

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/requests")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                routeTemplate = "/orders/:id",
                statusCode = 200,
                durationMs = 42,
                environment = "012345678901234567890123456789012345678901234567890",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", registeredProject!.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ingestion_rejects_a_route_template_longer_than_2048_characters()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var registeredProject = await registration.Content
            .ReadFromJsonAsync<RegisterProjectKeyResponseDto>();

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/requests")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                routeTemplate = $"/{new string('r', 2048)}",
                statusCode = 200,
                durationMs = 42,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", registeredProject!.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ingestion_rejects_a_revoked_ingestion_key()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/requests")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                routeTemplate = "/orders/:id",
                statusCode = 200,
                durationMs = 42,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", "revoked-ingestion-key");

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task replacing_an_ingestion_key_invalidates_the_previous_key()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var registeredProject = await registration.Content
            .ReadFromJsonAsync<RegisterProjectDetailsResponseDto>();

        var replacement = await client.PostAsync(
            $"/api/v1/projects/{registeredProject!.Id}/ingestion-key/rotate",
            content: null);

        Assert.True(replacement.IsSuccessStatusCode, $"Rotation status: {replacement.StatusCode}");

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/requests")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                routeTemplate = "/orders/:id",
                statusCode = 200,
                durationMs = 42,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", registeredProject.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task replacing_an_ingestion_key_allows_ingestion_with_the_new_key()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var registeredProject = await registration.Content
            .ReadFromJsonAsync<RegisterProjectDetailsResponseDto>();

        var replacement = await client.PostAsync(
            $"/api/v1/projects/{registeredProject!.Id}/ingestion-key/rotate",
            content: null);

        Assert.True(replacement.IsSuccessStatusCode, $"Rotation status: {replacement.StatusCode}");

        var replacementKey = await replacement.Content
            .ReadFromJsonAsync<RotateIngestionKeyResponseDto>();

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/requests")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                routeTemplate = "/orders/:id",
                statusCode = 200,
                durationMs = 42,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", replacementKey!.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }

    [Fact]
    public async Task ingestion_persists_a_valid_request_event()
    {
        var suffix = Guid.NewGuid().ToString("N");

        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var registeredProject = await registration.Content
            .ReadFromJsonAsync<RegisterProjectDetailsResponseDto>();
        var routeTemplate = $"/orders/{suffix}";

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/requests")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                routeTemplate,
                statusCode = 200,
                durationMs = 42,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", registeredProject!.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PulseDbContext>();
        var persistedCount = await db.Database.SqlQueryRaw<int>(
                "SELECT COUNT(*)::int AS \"Value\" FROM \"RequestEvents\" WHERE \"RouteTemplate\" = {0}",
                routeTemplate)
            .SingleAsync();

        Assert.Equal(1, persistedCount);
    }

}

public sealed record RegisterProjectResponseDto(
    Guid Id,
    string Name,
    string Slug,
    string Environment,
    string HealthUrl,
    string IngestionKey);

public sealed record RegisterProjectKeyResponseDto(string IngestionKey);

public sealed record RegisterProjectDetailsResponseDto(Guid Id, string IngestionKey);

public sealed record RotateIngestionKeyResponseDto(string IngestionKey);

public sealed class RunningDatabaseApiFactory : WebApplicationFactory<Program>
{
    public async Task SeedOwnerAsync()
    {
        using var scope = Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UserModel>>();

        if (await userManager.FindByEmailAsync("owner@example.test") is null)
        {
            var result = await userManager.CreateAsync(
                new UserModel
                {
                    UserName = "owner@example.test",
                    Email = "owner@example.test",
                    EmailConfirmed = true,
                },
                "pulse-test-password");

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(error => error.Description)));
            }
        }

        var projectService = scope.ServiceProvider.GetRequiredService<ProjectService>();
        if ((await projectService.ListAsync(CancellationToken.None))
            .All(project => project.Slug != "kinetiq"))
        {
            await projectService.RegisterAsync(
                new RegisterProjectRequestDto(
                    "Kinetiq",
                    "production",
                    "https://kinetiq.example/health",
                    "kinetiq"),
                CancellationToken.None);
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    $"Host=localhost;Port=5432;Database={Environment.GetEnvironmentVariable("POSTGRES_DB")};Username={Environment.GetEnvironmentVariable("POSTGRES_USER")};Password={Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")}",
                ["AvailabilityProbe:IntervalMilliseconds"] = "100",
                ["AvailabilityProbe:TimeoutMilliseconds"] = "25",
            }));
    }
}
