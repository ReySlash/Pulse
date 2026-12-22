using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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

    [Fact]
    public async Task ExceptionGroupsAreGroupedByTypeMessageAndRouteWithCounts()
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

        foreach (var exception in new[]
        {
            new { type = "OrderNotFoundError", message = "Order was not found.", route = "/orders/:id" },
            new { type = "OrderNotFoundError", message = "Order was not found.", route = "/orders/:id" },
            new { type = "OrderNotFoundError", message = "Order was not found.", route = "/customers/:id" },
        })
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/ingestion/exceptions")
            {
                Content = JsonContent.Create(new
                {
                    timestamp = DateTimeOffset.UtcNow,
                    exception.type,
                    exception.message,
                    stackTrace = "Error: failure",
                    routeTemplate = exception.route,
                    statusCode = 500,
                    environment = "production",
                }),
            };
            request.Headers.Add("X-Ingestion-Key", project!.IngestionKey);
            Assert.Equal(HttpStatusCode.Accepted, (await client.SendAsync(request)).StatusCode);
        }

        var response = await client.GetAsync($"/api/v1/projects/{project.Id}/exceptions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var groups = document!.RootElement.GetProperty("groups").EnumerateArray().ToArray();

        Assert.Equal(2, groups.Length);
        Assert.Contains(groups, group =>
            group.GetProperty("type").GetString() == "OrderNotFoundError"
            && group.GetProperty("message").GetString() == "Order was not found."
            && group.GetProperty("route").GetString() == "/orders/:id"
            && group.GetProperty("count").GetInt32() == 2);
    }

    [Fact]
    public async Task ExceptionGroupDetailsReturnFiveMostRecentExamplesNewestFirst()
    {
        // Arrange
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
        var project = await registration.Content
            .ReadFromJsonAsync<RegisterProjectDetailsResponseDto>();
        Assert.NotNull(project);

        for (var index = 0; index < 6; index++)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "/api/v1/ingestion/exceptions")
            {
                Content = JsonContent.Create(new
                {
                    timestamp = now.AddMinutes(-index),
                    type = "OrderNotFoundError",
                    message = "Order was not found.",
                    stackTrace = $"Error: failure {index}",
                    routeTemplate = "/orders/:id",
                    statusCode = 500,
                    environment = "production",
                }),
            };
            request.Headers.Add("X-Ingestion-Key", project!.IngestionKey);
            Assert.Equal(HttpStatusCode.Accepted, (await client.SendAsync(request)).StatusCode);
        }

        // Act
        var groupsResponse = await client.GetAsync($"/api/v1/projects/{project.Id}/exceptions");
        using var groupsDocument = await groupsResponse.Content.ReadFromJsonAsync<JsonDocument>();
        var group = groupsDocument!.RootElement.GetProperty("groups")
            .EnumerateArray()
            .Single();
        var groupId = group.GetProperty("id").GetString();

        // Act
        var response = await client.GetAsync(
            $"/api/v1/projects/{project.Id}/exceptions/{groupId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var root = document!.RootElement;
        Assert.Equal(6, root.GetProperty("group").GetProperty("count").GetInt32());

        var examples = root.GetProperty("examples").EnumerateArray().ToArray();
        Assert.Equal(5, examples.Length);
        Assert.Equal("Error: failure 0", examples[0].GetProperty("stackTrace").GetString());
        Assert.Equal("Error: failure 4", examples[4].GetProperty("stackTrace").GetString());
        Assert.All(examples, example =>
        {
            Assert.Equal("OrderNotFoundError", example.GetProperty("type").GetString());
            Assert.Equal("Order was not found.", example.GetProperty("message").GetString());
            Assert.Equal("/orders/:id", example.GetProperty("route").GetString());
            Assert.Equal(500, example.GetProperty("statusCode").GetInt32());
            Assert.Equal("production", example.GetProperty("environment").GetString());
        });
    }
}
