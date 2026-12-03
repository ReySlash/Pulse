using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace api.tests;

[Collection("identity-api")]
public sealed class IdentityApiTests(IdentityApiFixture fixture)
{
    [Fact]
    public async Task Csrf_bootstrap_sets_cookie_and_returns_token()
    {
        using var client = fixture.CreateClient();

        var (response, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), cookie => cookie.Contains("Antiforgery", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Sign_in_rejects_missing_csrf_token()
    {
        using var client = fixture.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/sign-in", new { email = "owner@example.com", password = IdentityApiFixture.OwnerPassword });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Sign_in_succeeds_and_sets_secure_cookie_attributes()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/sign-in")
        {
            Content = JsonContent.Create(new { email = "owner@example.com", password = IdentityApiFixture.OwnerPassword })
        };
        IdentityApiFixture.AddCsrf(request, token);

        var response = await client.SendAsync(request);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"), value => value.Contains("PulseAuth", StringComparison.Ordinal));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Contains("HttpOnly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("SameSite=Lax", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Sign_in_rejects_invalid_credentials()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/sign-in")
        {
            Content = JsonContent.Create(new { email = "owner@example.com", password = "wrong-password-123" })
        };
        IdentityApiFixture.AddCsrf(request, token);

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Sign_in_returns_retry_after_when_limiter_blocks()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);

        HttpResponseMessage? response = null;
        for (var attempt = 0; attempt < 5; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/sign-in")
            {
                Content = JsonContent.Create(new { email = "owner@example.com", password = "wrong-password-123" })
            };
            IdentityApiFixture.AddCsrf(request, token);
            response = await client.SendAsync(request);
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, response!.StatusCode);
        Assert.True(response.Headers.RetryAfter?.Delta is not null || response.Headers.RetryAfter?.Date is not null);
    }

    [Fact]
    public async Task Sign_out_requires_authorization_and_csrf()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        var unauthorized = await client.PostAsync("/api/auth/sign-out", content: null);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);

        using var signIn = new HttpRequestMessage(HttpMethod.Post, "/api/auth/sign-in")
        {
            Content = JsonContent.Create(new { email = "owner@example.com", password = IdentityApiFixture.OwnerPassword })
        };
        IdentityApiFixture.AddCsrf(signIn, token);
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(signIn)).StatusCode);

        var missingCsrf = await client.PostAsync("/api/auth/sign-out", content: null);
        Assert.Equal(HttpStatusCode.BadRequest, missingCsrf.StatusCode);

        (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var signOut = new HttpRequestMessage(HttpMethod.Post, "/api/auth/sign-out");
        IdentityApiFixture.AddCsrf(signOut, token);
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(signOut)).StatusCode);
    }

    [Fact]
    public async Task Session_is_rejected_after_seven_day_absolute_lifetime()
    {
        using var client = fixture.CreateClient();
        var (_, token) = await IdentityApiFixture.BootstrapCsrfAsync(client);
        using var signIn = new HttpRequestMessage(HttpMethod.Post, "/api/auth/sign-in")
        {
            Content = JsonContent.Create(new { email = "owner@example.com", password = IdentityApiFixture.OwnerPassword })
        };
        IdentityApiFixture.AddCsrf(signIn, token);
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(signIn)).StatusCode);

        fixture.Clock.Advance(TimeSpan.FromDays(7) + TimeSpan.FromSeconds(1));

        using var signOut = new HttpRequestMessage(HttpMethod.Post, "/api/auth/sign-out");
        IdentityApiFixture.AddCsrf(signOut, token);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(signOut)).StatusCode);
    }

    [Fact]
    public async Task Allowed_preview_origin_receives_credentialed_cors_headers()
    {
        using var client = fixture.CreateClient(IdentityApiFixture.PreviewOrigin);
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/auth/sign-in");
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "content-type,x-csrf-token");

        var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(IdentityApiFixture.PreviewOrigin, response.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.Contains("true", response.Headers.GetValues("Access-Control-Allow-Credentials"));
    }

    [Fact]
    public async Task Unapproved_origin_does_not_receive_cors_headers()
    {
        using var client = fixture.CreateClient("https://unrelated.example");
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/auth/sign-in");
        request.Headers.Add("Access-Control-Request-Method", "POST");

        var response = await client.SendAsync(request);

        Assert.DoesNotContain(response.Headers, header => header.Key.Equals("Access-Control-Allow-Origin", StringComparison.OrdinalIgnoreCase));
    }
}
