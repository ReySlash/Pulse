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
        client = factory.CreateClient();
    }

    [Fact]
    public async Task authenticated_owner_can_register_kinetiq_with_public_https_health_url()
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
    }
}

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
