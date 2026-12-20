using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace api.tests;

public sealed class ProjectMetricsTests : IClassFixture<RunningDatabaseApiFactory>, IAsyncLifetime
{
    private readonly HttpClient client;
    private readonly RunningDatabaseApiFactory factory;

    public ProjectMetricsTests(RunningDatabaseApiFactory factory)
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
    public async Task metrics_return_expected_values_for_a_populated_time_range()
    {
        var suffix = Guid.NewGuid().ToString("N");
        var now = DateTimeOffset.UtcNow;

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
        Assert.NotNull(registeredProject);

        var events = new[]
        {
            new { timestamp = now.AddHours(-1), statusCode = 200, durationMs = 100 },
            new { timestamp = now.AddHours(-2), statusCode = 500, durationMs = 200 },
            new { timestamp = now.AddHours(-3), statusCode = 503, durationMs = 300 },
            new { timestamp = now.AddHours(-4), statusCode = 404, durationMs = 400 },
        };

        foreach (var telemetry in events)
        {
            using var ingestionRequest = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/ingestion/requests")
            {
                Content = JsonContent.Create(new
                {
                    telemetry.timestamp,
                    routeTemplate = "/orders/:id",
                    telemetry.statusCode,
                    telemetry.durationMs,
                    environment = "production",
                }),
            };
            ingestionRequest.Headers.Add("X-Ingestion-Key", registeredProject.IngestionKey);

            var ingestionResponse = await client.SendAsync(ingestionRequest);

            Assert.Equal(HttpStatusCode.Accepted, ingestionResponse.StatusCode);
        }

        var response = await client.GetAsync(
            $"/api/v1/projects/{registeredProject.Id}/metrics?range=24h");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var metrics = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var root = metrics!.RootElement;

        Assert.Equal(4, root.GetProperty("requestVolume").GetInt32());
        Assert.Equal(0.5, root.GetProperty("errorRate").GetDouble());
        Assert.Equal(400, root.GetProperty("p95Duration").GetDouble());
    }

    [Fact]
    public async Task metrics_change_for_different_supported_time_ranges()
    {
        var suffix = Guid.NewGuid().ToString("N");
        var now = DateTimeOffset.UtcNow;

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

        var project = await registration.Content
            .ReadFromJsonAsync<RegisterProjectDetailsResponseDto>();
        Assert.NotNull(project);

        var events = new[]
        {
            new { timestamp = now.AddHours(-1), statusCode = 200, durationMs = 100 },
            new { timestamp = now.AddDays(-2), statusCode = 500, durationMs = 200 },
            new { timestamp = now.AddDays(-10), statusCode = 503, durationMs = 300 },
        };

        foreach (var telemetry in events)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/ingestion/requests")
            {
                Content = JsonContent.Create(new
                {
                    telemetry.timestamp,
                    routeTemplate = "/orders/:id",
                    telemetry.statusCode,
                    telemetry.durationMs,
                    environment = "production",
                }),
            };
            request.Headers.Add("X-Ingestion-Key", project.IngestionKey);

            Assert.Equal(
                HttpStatusCode.Accepted,
                (await client.SendAsync(request)).StatusCode);
        }

        var expected = new[]
        {
            new { range = "24h", volume = 1, errors = 0d, p95 = 100d },
            new { range = "7d", volume = 2, errors = 0.5d, p95 = 200d },
            new { range = "30d", volume = 3, errors = 2d / 3d, p95 = 300d },
        };

        foreach (var metrics in expected)
        {
            var response = await client.GetAsync(
                $"/api/v1/projects/{project.Id}/metrics?range={metrics.range}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            using var document = await response.Content.ReadFromJsonAsync<JsonDocument>();
            var root = document!.RootElement;
            Assert.Equal(metrics.volume, root.GetProperty("requestVolume").GetInt32());
            Assert.Equal(metrics.errors, root.GetProperty("errorRate").GetDouble());
            Assert.Equal(metrics.p95, root.GetProperty("p95Duration").GetDouble());
        }
    }
}
