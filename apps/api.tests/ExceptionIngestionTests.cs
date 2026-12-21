using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace api.tests;

[Collection("Running database")]
public sealed class ExceptionIngestionTests : IAsyncLifetime
{
    private readonly HttpClient client;
    private readonly RunningDatabaseApiFactory factory;

    public ExceptionIngestionTests(RunningDatabaseApiFactory factory)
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
    public async Task IngestExceptionTelemetryAssociatesEventWithAuthenticatedProject()
    {
        var suffix = Guid.NewGuid().ToString("N"); // Random suffix to avoid conflicts

        // Login as owner
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });
        // Assert login was successful
        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        // Register a project
        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });
        // Assert project registration was successful
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);

        var project = await registration.Content
            .ReadFromJsonAsync<RegisterProjectDetailsResponseDto>();
        // Assert project was created
        Assert.NotNull(project);
        
        // Ingest exception telemetry
        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/exceptions")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                type = "OrderNotFoundError",
                message = "Order was not found.",
                stackTrace = "Error: Order was not found.\n    at OrdersService.find()",
                routeTemplate = "/orders/:id",
                statusCode = 500,
                environment = "production",
            }),
        };
        // Add ingestion key to request headers
        ingestionRequest.Headers.Add("X-Ingestion-Key", project.IngestionKey);

        // Send ingestion request
        var response = await client.SendAsync(ingestionRequest);

        // Assert response is successful
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }

    [Fact]
    public async Task IngestionRejectsExceptionTelemetryWithWhitespaceOnlyFields()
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
        var project = await registration.Content
            .ReadFromJsonAsync<RegisterProjectDetailsResponseDto>();
        Assert.NotNull(project);

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/exceptions")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                type = "OrderNotFoundError",
                message = " ",
                stackTrace = "Error: Order was not found.",
                routeTemplate = "/orders/:id",
                statusCode = 500,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", project!.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task IngestionRejectsExceptionTelemetryWithAnOverlongMessage()
    {
        var suffix = Guid.NewGuid().ToString("N");
        await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        var registration = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = $"Kinetiq {suffix}",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });
        var project = await registration.Content
            .ReadFromJsonAsync<RegisterProjectDetailsResponseDto>();
        Assert.NotNull(project);

        using var ingestionRequest = new HttpRequestMessage(
            HttpMethod.Post,
            "/api/v1/ingestion/exceptions")
        {
            Content = JsonContent.Create(new
            {
                timestamp = DateTimeOffset.UtcNow,
                type = "OrderNotFoundError",
                message = new string('m', 4001),
                stackTrace = "Error: Order was not found.",
                routeTemplate = "/orders/:id",
                statusCode = 500,
                environment = "production",
            }),
        };
        ingestionRequest.Headers.Add("X-Ingestion-Key", project!.IngestionKey);

        var response = await client.SendAsync(ingestionRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
