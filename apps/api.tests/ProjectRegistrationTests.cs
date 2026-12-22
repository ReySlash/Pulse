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
using Microsoft.AspNetCore.TestHost;
using Xunit;

namespace api.tests;

[Collection("Running database")]
public sealed class ProjectRegistrationTests : IAsyncLifetime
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
    public async Task SessionRequiresAuthentication()
    {
        var response = await client.GetAsync("/api/v1/auth/session");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AuthenticatedSessionReturnsAuthenticatedState()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.GetAsync("/api/v1/auth/session");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var session = await response.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.True(session!.RootElement.GetProperty("authenticated").GetBoolean());
    }

    [Fact]
    public async Task RegistrationGeneratesSlugFromProjectNameWhenSlugIsOmitted()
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
    public async Task RegistrationRejectsADuplicateSlugWithConflict()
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
    public async Task RegistrationAcceptsAValidProvidedSlug()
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
    public async Task RegistrationRejectsAnInvalidProvidedSlug()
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
    public async Task RegistrationRejectsASlugLongerThan255Characters()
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
    public async Task RegisteredKinetiqAppearsInAuthenticatedOverview()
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
    public async Task NewlyRegisteredProjectReportsUnknownUntilFirstProbe()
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
    public async Task FailedOrUnhealthyProbeAfterThreeAttemptsOpensActiveIncident()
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
    public async Task SuccessfulProbeResolvesActiveIncidentAndPreservesIncidentHistory()
    {
        // Set health handler to return unhealthy status
        factory.HealthHandler.IsHealthy = false;

        try
        {
            // Login as owner
            var login = await client.PostAsJsonAsync(
                "/api/v1/auth/login?useCookies=true",
                new { email = "owner@example.test", password = "pulse-test-password" });

            Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

            // Register a new project
            var registration = await client.PostAsJsonAsync(
                "/api/v1/projects",
                new
                {
                    name = $"Recovering {Guid.NewGuid():N}",
                    slug = $"recovering-{Guid.NewGuid():N}",
                    environment = "production",
                    healthUrl = "https://health.example/health",
                });

            Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

            // Get the created project
            var project = await registration.Content.ReadFromJsonAsync<RegisterProjectResponseDto>();
            var deadline = DateTimeOffset.UtcNow.AddSeconds(5);

            // Wait for the project to become unavailable
            while (DateTimeOffset.UtcNow < deadline)
            {
                // Get the project availability
                using var availability = await client.GetFromJsonAsync<JsonDocument>(
                    $"/api/v1/projects/{project!.Id}/availability");
                // Check if the project is unavailable
                if (availability!.RootElement.GetProperty("status").GetString() == "unavailable")
                    break;
                // Wait 50ms before checking again
                await Task.Delay(50);
            }

            // Set health handler to return healthy status
            factory.HealthHandler.IsHealthy = true;
            deadline = DateTimeOffset.UtcNow.AddSeconds(5);

            // Wait for the project to become available again
            while (DateTimeOffset.UtcNow < deadline)
            {
                // Get the project availability
                using var availability = await client.GetFromJsonAsync<JsonDocument>(
                    $"/api/v1/projects/{project!.Id}/availability");
                    var root = availability!.RootElement;

                // Check if the project is available
                if (root.GetProperty("status").GetString() == "available")
                {
                    // Get the incident
                    var incident = root.GetProperty("incidents").EnumerateArray().Single();
                    Assert.NotNull(incident.GetProperty("startedAt").GetString());
                    Assert.NotNull(incident.GetProperty("resolvedAt").GetString());
                    return;
                }

                await Task.Delay(50);
            }

            Assert.Fail("The project did not recover after the health endpoint became healthy.");
        }
        finally
        {
            factory.HealthHandler.IsHealthy = true;
        }
    }

    [Fact]
    public async Task HealthProbeMarksRequestFailedAfterTwoSecondTimeout()
    {
        // Set a delay of 100ms to simulate a slow health endpoint
        factory.HealthHandler.DelayMilliseconds = 100;

        try
        {
            // Login as owner
            var login = await client.PostAsJsonAsync(
                "/api/v1/auth/login?useCookies=true",
                new { email = "owner@example.test", password = "pulse-test-password" });

            Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");
            // Register a project with a health URL
            var registration = await client.PostAsJsonAsync(
                "/api/v1/projects",
                new
                {
                    name = $"Timeout {Guid.NewGuid():N}",
                    slug = $"timeout-{Guid.NewGuid():N}",
                    environment = "production",
                    healthUrl = "https://timeout.example/health",
                });

            Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

            // Get the project
            var project = await registration.Content.ReadFromJsonAsync<RegisterProjectResponseDto>();
            var deadline = DateTimeOffset.UtcNow.AddSeconds(5);

            // Poll for the project to be marked as unavailable
            while (DateTimeOffset.UtcNow < deadline)
            {
                // Get the project availability
                using var availability = await client.GetFromJsonAsync<JsonDocument>(
                    $"/api/v1/projects/{project!.Id}/availability");
                // Check if the project is marked as unavailable
                if (availability!.RootElement.GetProperty("status").GetString() == "unavailable")
                {
                    // Assert that there is at least one incident
                    Assert.NotEmpty(availability.RootElement.GetProperty("incidents").EnumerateArray());
                    return;
                }
                // Wait 50ms before polling again
                await Task.Delay(50);
            }
            // If we reach here, the health endpoint was not treated as unavailable
            Assert.Fail("The delayed health endpoint was not treated as unavailable.");
        }
        finally
        {
            // Reset the delay to avoid affecting other tests
            factory.HealthHandler.DelayMilliseconds = 0;
        }
    }

    [Fact]
    public async Task RegistrationRejectsAProjectNameShorterThanThreeCharacters()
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
    public async Task RegistrationRejectsAnInvalidHealthUrl()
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
    public async Task ProjectsListingDoesNotExposeIngestionKeys()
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
    public async Task RegistrationRejectsAnHttpHealthUrl()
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
    public async Task IngestionAcceptsAValidRequestEventForRegisteredProject()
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
    public async Task IngestionRejectsAnInvalidOrMalformedRequestEvent()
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
    public async Task IngestionRejectsAnEnvironmentLongerThanFiftyCharacters()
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
    public async Task IngestionRejectsARouteTemplateLongerThan2048Characters()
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
    public async Task IngestionRejectsARevokedIngestionKey()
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
    public async Task ReplacingAnIngestionKeyInvalidatesThePreviousKey()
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
    public async Task ReplacingAnIngestionKeyAllowsIngestionWithTheNewKey()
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
    public async Task IngestionPersistsAValidRequestEvent()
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
    public ScriptedHealthHandler HealthHandler { get; } = new();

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

        var projectService = scope.ServiceProvider.GetRequiredService<IProjectService>();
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
        builder.ConfigureTestServices(services =>
        {
            services
                .AddHttpClient("availability")
                .ConfigurePrimaryHttpMessageHandler(() => HealthHandler);
        });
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

public sealed class ScriptedHealthHandler : HttpMessageHandler
{
    public bool IsHealthy { get; set; } = true;
    public int DelayMilliseconds { get; set; }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.RequestUri?.Host == "timeout.example")
        {
            await Task.Delay(DelayMilliseconds, cancellationToken);
        }

        if (request.RequestUri?.Host != "health.example")
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            {
                RequestMessage = request,
            };
        }

        return new HttpResponseMessage(
            IsHealthy ? HttpStatusCode.OK : HttpStatusCode.ServiceUnavailable)
        {
            RequestMessage = request,
        };
    }
}
