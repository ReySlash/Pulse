using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using Xunit;

namespace api.tests;

public sealed class ProjectsDatabaseAvailabilityTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder("postgres:18.4-alpine3.24")
        .WithDatabase("pulse_database_failure_tests")
        .WithUsername("pulse")
        .WithPassword("pulse-test-password")
        .Build();

    private WebApplicationFactory<Program> factory = null!;
    private string connectionString = null!;

    public async Task InitializeAsync()
    {
        await postgres.StartAsync();
        connectionString = postgres.GetConnectionString();

        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
            builder.UseSetting("OwnerProvisioning:Email", string.Empty);
            builder.UseSetting("OwnerProvisioning:Password", string.Empty);
            builder.UseSetting("IngestionCredentials:HmacKeyBase64", Convert.ToBase64String(new byte[32]));
            builder.ConfigureServices(services =>
            {
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthenticationHandler.TestScheme;
                    options.DefaultChallengeScheme = TestAuthenticationHandler.TestScheme;
                }).AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                    TestAuthenticationHandler.TestScheme,
                    _ => { });
            });
        });
    }

    [Fact]
    public async Task Project_reads_return_service_unavailable_when_database_is_unreachable()
    {
        // Arrange
        await postgres.StopAsync();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("https://localhost")
        });

        // Act
        using var listResponse = await client.GetAsync("/api/projects");
        using var getResponse = await client.GetAsync($"/api/projects/{Guid.NewGuid()}");
        var listProblem = await listResponse.Content.ReadFromJsonAsync<JsonElement>();
        var getProblem = await getResponse.Content.ReadFromJsonAsync<JsonElement>();

        // Assert
        AssertDatabaseUnavailable(listResponse, listProblem);
        AssertDatabaseUnavailable(getResponse, getProblem);
    }

    public async Task DisposeAsync()
    {
        factory.Dispose();
        await postgres.DisposeAsync();
    }

    private static void AssertDatabaseUnavailable(HttpResponseMessage response, JsonElement problem)
    {
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("https://pulse/errors/database-unavailable", problem.GetProperty("type").GetString());
        Assert.Equal("Database unavailable", problem.GetProperty("title").GetString());
        Assert.Equal(503, problem.GetProperty("status").GetInt32());
        Assert.Equal("The service is temporarily unavailable.", problem.GetProperty("detail").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
    }

    private sealed class TestAuthenticationHandler(
        Microsoft.Extensions.Options.IOptionsMonitor<AuthenticationSchemeOptions> options,
        Microsoft.Extensions.Logging.ILoggerFactory logger,
        System.Text.Encodings.Web.UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        public const string TestScheme = "DatabaseFailureTest";

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, "database-failure-test-owner")],
                TestScheme);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, TestScheme);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
