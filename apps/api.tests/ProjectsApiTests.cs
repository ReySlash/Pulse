using System.Net;
using System.Net.Http.Json;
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
    public async Task Owner_can_create_archive_and_issue_a_production_credential()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        await SignInAsync(client, token);

        using var createProject = new HttpRequestMessage(HttpMethod.Post, "/api/projects")
        {
            Content = JsonContent.Create(new
            {
                displayName = "Kinetiq",
                slug = $"kinetiq-{Guid.NewGuid():N}",
                productionHealthUrl = "https://kinetiq.example/health"
            })
        };
        IdentityApiFixture.AddCsrf(createProject, token);
        var projectResponse = await client.SendAsync(createProject);
        var project = await projectResponse.Content.ReadFromJsonAsync<ProjectResponse>();

        Assert.Equal(HttpStatusCode.Created, projectResponse.StatusCode);
        Assert.NotNull(project);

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
        using var archive = new HttpRequestMessage(HttpMethod.Post, $"/api/projects/{project.Id}/archive");
        IdentityApiFixture.AddCsrf(archive, token);
        Assert.Equal(HttpStatusCode.OK, (await client.SendAsync(archive)).StatusCode);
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
