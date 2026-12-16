using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace api.tests;

public sealed class ProjectRegistrationTests : IClassFixture<RunningDatabaseApiFactory>
{
    private readonly HttpClient client;

    public ProjectRegistrationTests(RunningDatabaseApiFactory factory)
    {
        client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });
    }

    [Fact]
    public async Task registration_generates_slug_from_project_name_when_slug_is_omitted()
    {
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "Kinetiq",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var project = await response.Content.ReadFromJsonAsync<RegisterProjectResponse>();

        Assert.Equal("kinetiq", project?.Slug);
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
        var login = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.True(login.IsSuccessStatusCode, $"Login status: {login.StatusCode}");

        var response = await client.PostAsJsonAsync(
            "/api/v1/projects",
            new
            {
                name = "Kinetiq Production",
                slug = "kinetiq-production",
                environment = "production",
                healthUrl = "https://kinetiq.example/health",
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var project = await response.Content.ReadFromJsonAsync<RegisterProjectResponse>();

        Assert.Equal("kinetiq-production", project?.Slug);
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
}

public sealed record RegisterProjectResponse(string Slug);

public sealed class RunningDatabaseApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    $"Host=localhost;Port=5432;Database={Environment.GetEnvironmentVariable("POSTGRES_DB")};Username={Environment.GetEnvironmentVariable("POSTGRES_USER")};Password={Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")}",
            }));
    }
}
