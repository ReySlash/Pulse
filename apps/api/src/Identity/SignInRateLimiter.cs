using System.Collections.Concurrent;
using System.Net;

namespace api.src.Identity;

public sealed class SignInRateLimiter
{
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
    private const int MaxFailedAttempts = 5;
    private readonly ConcurrentDictionary<string, FailureWindow> windows = new();

    public bool IsBlocked(string? email, IPAddress? remoteIp)
    {
        return IsBlockedFor(AccountKey(email)) || IsBlockedFor(IpKey(remoteIp));
    }

    public void RecordFailure(string? email, IPAddress? remoteIp)
    {
        RecordFailureFor(AccountKey(email));
        RecordFailureFor(IpKey(remoteIp));
    }

    public void Reset(string? email, IPAddress? remoteIp)
    {
        windows.TryRemove(AccountKey(email), out _);
        windows.TryRemove(IpKey(remoteIp), out _);
    }

    private bool IsBlockedFor(string key)
    {
        if (!windows.TryGetValue(key, out var window))
        {
            return false;
        }

        lock (window)
        {
            if (DateTimeOffset.UtcNow - window.StartedAt >= Window)
            {
                windows.TryRemove(new KeyValuePair<string, FailureWindow>(key, window));
                return false;
            }

            return window.FailedAttempts >= MaxFailedAttempts;
        }
    }

    private void RecordFailureFor(string key)
    {
        var window = windows.GetOrAdd(key, _ => new FailureWindow(DateTimeOffset.UtcNow));

        lock (window)
        {
            if (DateTimeOffset.UtcNow - window.StartedAt >= Window)
            {
                window.StartedAt = DateTimeOffset.UtcNow;
                window.FailedAttempts = 0;
            }

            window.FailedAttempts++;
        }
    }

    private static string AccountKey(string? email) =>
        $"account:{email?.Trim().ToUpperInvariant() ?? "<empty>"}";

    private static string IpKey(IPAddress? remoteIp) =>
        $"ip:{remoteIp?.ToString() ?? "unknown"}";

    private sealed class FailureWindow(DateTimeOffset startedAt)
    {
        public DateTimeOffset StartedAt { get; set; } = startedAt;

        public int FailedAttempts { get; set; }
    }
}
