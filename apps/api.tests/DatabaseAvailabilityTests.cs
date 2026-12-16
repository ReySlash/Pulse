using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace api.tests;

public sealed class DatabaseAvailabilityTests : IClassFixture<UnavailableDatabaseApiFactory>
{
    private readonly HttpClient client;

    public DatabaseAvailabilityTests(UnavailableDatabaseApiFactory factory)
    {
        client = factory.CreateClient();
    }

    [Fact]
    public async Task database_unavailable_returns_service_unavailable()
    {
        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/login?useCookies=true",
            new { email = "owner@example.test", password = "pulse-test-password" });

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task public_registration_is_disabled_after_owner_bootstrap()
    {
        var response = await client.PostAsJsonAsync(
            "/api/v1/auth/register",
            new { email = "new-owner@example.test", password = "pulse-test-password" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

public sealed class UnavailableDatabaseApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    "Host=127.0.0.1;Port=1;Database=unavailable;Username=invalid;Password=invalid;Timeout=1",
            }));
    }
}
