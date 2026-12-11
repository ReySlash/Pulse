using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace api.tests;

[Collection("identity-api")]
public sealed class ProjectsApiTests(IdentityApiFixture fixture)
{
    [Fact]
    public async Task Project_management_requires_owner_authentication()
    {
        using var client = fixture.CreateClient();

        var response = await client.GetAsync("/api/projects");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Project_not_found_returns_problem_details()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        await SignInAsync(client, token);

        var response = await client.GetAsync($"/api/projects/{Guid.NewGuid()}");
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("https://pulse/errors/project-not-found", problem.GetProperty("type").GetString());
        Assert.Equal("Project not found", problem.GetProperty("title").GetString());
        Assert.Equal(404, problem.GetProperty("status").GetInt32());
        Assert.Contains("was not found", problem.GetProperty("detail").GetString(), StringComparison.Ordinal);
        Assert.Equal($"/api/projects/{response.RequestMessage!.RequestUri!.Segments[^1]}", problem.GetProperty("instance").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
    }

    [Fact]
    public async Task Duplicate_project_slug_returns_conflict_problem_details()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        await SignInAsync(client, token);
        var slug = $"kinetiq-{Guid.NewGuid():N}";

        using var firstRequest = new HttpRequestMessage(HttpMethod.Post, "/api/projects")
        {
            Content = JsonContent.Create(new
            {
                displayName = "Kinetiq",
                slug,
                productionHealthUrl = "https://kinetiq.example/health"
            })
        };
        IdentityApiFixture.AddCsrf(firstRequest, token);
        Assert.Equal(HttpStatusCode.Created, (await client.SendAsync(firstRequest)).StatusCode);

        (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var duplicateRequest = new HttpRequestMessage(HttpMethod.Post, "/api/projects")
        {
            Content = JsonContent.Create(new
            {
                displayName = "Duplicate",
                slug = slug.ToUpperInvariant(),
                productionHealthUrl = "https://duplicate.example/health"
            })
        };
        IdentityApiFixture.AddCsrf(duplicateRequest, token);

        var response = await client.SendAsync(duplicateRequest);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("https://pulse/errors/project-conflict", problem.GetProperty("type").GetString());
        Assert.Equal("Project conflict", problem.GetProperty("title").GetString());
        Assert.Equal(409, problem.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Credential_not_found_returns_credential_problem_details()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        await SignInAsync(client, token);
        var displayName = $"Kinetiq {Guid.NewGuid():N}";

        using var createProject = new HttpRequestMessage(HttpMethod.Post, "/api/projects")
        {
            Content = JsonContent.Create(new
            {
                displayName,
                productionHealthUrl = "https://kinetiq.example/health"
            })
        };
        IdentityApiFixture.AddCsrf(createProject, token);
        var projectResponse = await client.SendAsync(createProject);
        var project = await projectResponse.Content.ReadFromJsonAsync<ProjectResponse>();

        (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var revoke = new HttpRequestMessage(HttpMethod.Patch, $"/api/projects/{project!.Id}/credentials/{Guid.NewGuid()}/revoke");
        IdentityApiFixture.AddCsrf(revoke, token);

        var response = await client.SendAsync(revoke);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("https://pulse/errors/credential-not-found", problem.GetProperty("type").GetString());
        Assert.Equal("Credential not found", problem.GetProperty("title").GetString());
        Assert.Equal(404, problem.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Invalid_project_patch_returns_problem_details()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        await SignInAsync(client, token);

        using var request = new HttpRequestMessage(HttpMethod.Patch, $"/api/projects/{Guid.NewGuid()}")
        {
            Content = JsonContent.Create(new { slug = (string?)null })
        };
        IdentityApiFixture.AddCsrf(request, token);

        var response = await client.SendAsync(request);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("Validation failed", problem.GetProperty("title").GetString());
        Assert.Equal(400, problem.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Owner_can_create_archive_and_issue_a_production_credential()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        await SignInAsync(client, token);
        var displayName = $"Kinetiq {Guid.NewGuid():N}";

        using var createProject = new HttpRequestMessage(HttpMethod.Post, "/api/projects")
        {
            Content = JsonContent.Create(new
            {
                displayName,
                productionHealthUrl = "https://kinetiq.example/health"
            })
        };
        IdentityApiFixture.AddCsrf(createProject, token);
        var projectResponse = await client.SendAsync(createProject);
        var project = await projectResponse.Content.ReadFromJsonAsync<ProjectResponse>();

        Assert.Equal(HttpStatusCode.Created, projectResponse.StatusCode);
        Assert.NotNull(project);
        Assert.Equal(displayName.ToLowerInvariant().Replace(' ', '-'), project!.Slug);
        Assert.Equal($"/api/projects/{project!.Id}", projectResponse.Headers.Location?.AbsolutePath);

        (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var createCredential = new HttpRequestMessage(HttpMethod.Post, $"/api/projects/{project!.Id}/credentials");
        IdentityApiFixture.AddCsrf(createCredential, token);
        var credentialResponse = await client.SendAsync(createCredential);
        var issued = await credentialResponse.Content.ReadFromJsonAsync<IssuedCredentialResponse>();

        Assert.Equal(HttpStatusCode.Created, credentialResponse.StatusCode);
        Assert.NotNull(issued);
        Assert.StartsWith("pulse_", issued!.Secret, StringComparison.Ordinal);

        (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var replaceCredential = new HttpRequestMessage(HttpMethod.Post, $"/api/projects/{project.Id}/credentials/{issued.Credential.Id}/replace");
        IdentityApiFixture.AddCsrf(replaceCredential, token);
        var replacementResponse = await client.SendAsync(replaceCredential);
        Assert.Equal(HttpStatusCode.Created, replacementResponse.StatusCode);

        (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var archive = new HttpRequestMessage(HttpMethod.Patch, $"/api/projects/{project.Id}/archive");
        IdentityApiFixture.AddCsrf(archive, token);
        Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(archive)).StatusCode);

        (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var restore = new HttpRequestMessage(HttpMethod.Patch, $"/api/projects/{project.Id}/restore");
        IdentityApiFixture.AddCsrf(restore, token);
        Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(restore)).StatusCode);
    }

    private static async Task SignInAsync(HttpClient client, string token)
    {
        using var signIn = new HttpRequestMessage(HttpMethod.Post, "/api/auth/sign-in")
        {
            Content = JsonContent.Create(new { email = "owner@example.com", password = IdentityApiFixture.OwnerPassword })
        };
        IdentityApiFixture.AddCsrf(signIn, token);
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(signIn)).StatusCode);
    }

    private sealed record ProjectResponse(Guid Id, string DisplayName, string Slug, string ProductionHealthUrl, int Status, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

    private sealed record IssuedCredentialResponse(IssuedCredentialDetails Credential, string Secret);

    private sealed record IssuedCredentialDetails(Guid Id, Guid ProjectId, int Environment, string KeyPrefix, DateTimeOffset CreatedAt, DateTimeOffset? RevokedAt, Guid? ReplacedByCredentialId);
}
