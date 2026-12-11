using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using api.src.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace api.tests;

public sealed class IdentitySecurityTests
{
    [Fact]
    public void SignInRateLimiter_blocks_account_after_five_failures()
    {
        var limiter = new SignInRateLimiter();
        var email = "owner@example.com";
        var ip = IPAddress.Parse("203.0.113.10");

        for (var attempt = 0; attempt < 5; attempt++)
        {
            limiter.RecordFailure(email, ip);
        }

        Assert.True(limiter.IsBlocked(email, IPAddress.Parse("203.0.113.11")));
    }

    [Fact]
    public void SignInRateLimiter_blocks_ip_across_accounts()
    {
        var limiter = new SignInRateLimiter();
        var ip = IPAddress.Parse("203.0.113.10");

        for (var attempt = 0; attempt < 5; attempt++)
        {
            limiter.RecordFailure($"owner-{attempt}@example.com", ip);
        }

        Assert.True(limiter.IsBlocked("different@example.com", ip));
    }

    [Fact]
    public void SignInRateLimiter_reset_clears_account_and_ip_buckets()
    {
        var limiter = new SignInRateLimiter();
        var email = "owner@example.com";
        var ip = IPAddress.Parse("203.0.113.10");

        for (var attempt = 0; attempt < 5; attempt++)
        {
            limiter.RecordFailure(email, ip);
        }

        limiter.Reset(email, ip);

        Assert.False(limiter.IsBlocked(email, ip));
    }

    [Fact]
    public void SignInRateLimiter_periodic_cleanup_removes_expired_entries()
    {
        var clock = new ManualTimeProvider(DateTimeOffset.UtcNow);
        using var limiter = new SignInRateLimiter(clock, TimeSpan.FromHours(1));

        limiter.RecordFailure("owner@example.com", IPAddress.Parse("203.0.113.10"));
        clock.Advance(TimeSpan.FromMinutes(15));

        limiter.CleanupExpiredEntries();

        Assert.Equal(0, limiter.TrackedEntryCount);
    }

    [Fact]
    public async Task PwnedPasswordValidator_rejects_a_password_found_in_response()
    {
        const string password = "password";
        var hash = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(password)));
        var client = new HttpClient(new StubHandler($"{hash[5..]}:123"))
        {
            BaseAddress = new Uri("https://api.pwnedpasswords.com/")
        };
        var validator = new PwnedPasswordValidator(
            new StubHttpClientFactory(client),
            NullLogger<PwnedPasswordValidator>.Instance);

        var result = await validator.ValidateAsync(null!, new ApplicationUser(), password);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.Code == "PasswordBreached");
    }

    [Fact]
    public async Task PwnedPasswordValidator_fails_closed_when_service_is_unavailable()
    {
        var client = new HttpClient(new StubHandler(new HttpRequestException()))
        {
            BaseAddress = new Uri("https://api.pwnedpasswords.com/")
        };
        var validator = new PwnedPasswordValidator(
            new StubHttpClientFactory(client),
            NullLogger<PwnedPasswordValidator>.Instance);

        var result = await validator.ValidateAsync(null!, new ApplicationUser(), "a-strong-test-password");

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, error => error.Code == "PasswordScreeningUnavailable");
    }

    private sealed class StubHttpClientFactory(HttpClient client) : IHttpClientFactory
    {
        public HttpClient CreateClient(string name) => client;
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly string? body;
        private readonly Exception? exception;

        public StubHandler(string body) => this.body = body;

        public StubHandler(Exception exception) => this.exception = exception;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (exception is not null)
            {
                return Task.FromException<HttpResponseMessage>(exception);
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body!)
            });
        }
    }
}
