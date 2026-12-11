using System.Collections.Concurrent;
using System.Net;

namespace api.src.Identity;

public sealed class SignInRateLimiter : IDisposable
{
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan CleanupInterval = TimeSpan.FromMinutes(1);
    private const int MaxFailedAttempts = 5;
    private readonly ConcurrentDictionary<string, FailureWindow> windows = new();
    private readonly TimeProvider timeProvider;
    private readonly Timer cleanupTimer;

    public SignInRateLimiter() : this(TimeProvider.System, CleanupInterval)
    {
    }

    internal SignInRateLimiter(TimeProvider timeProvider, TimeSpan cleanupInterval)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(cleanupInterval, TimeSpan.Zero);

        this.timeProvider = timeProvider;
        cleanupTimer = new Timer(_ => CleanupExpiredEntries(), null, cleanupInterval, cleanupInterval);
    }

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

    public void Dispose() => cleanupTimer.Dispose();

    internal int TrackedEntryCount => windows.Count;

    internal void CleanupExpiredEntries()
    {
        var now = timeProvider.GetUtcNow();

        foreach (var entry in windows)
        {
            lock (entry.Value)
            {
                if (now - entry.Value.StartedAt >= Window)
                {
                    windows.TryRemove(new KeyValuePair<string, FailureWindow>(entry.Key, entry.Value));
                }
            }
        }
    }

    private bool IsBlockedFor(string key)
    {
        if (!windows.TryGetValue(key, out var window))
        {
            return false;
        }

        lock (window)
        {
            if (timeProvider.GetUtcNow() - window.StartedAt >= Window)
            {
                windows.TryRemove(new KeyValuePair<string, FailureWindow>(key, window));
                return false;
            }

            return window.FailedAttempts >= MaxFailedAttempts;
        }
    }

    private void RecordFailureFor(string key)
    {
        var window = windows.GetOrAdd(key, _ => new FailureWindow(timeProvider.GetUtcNow()));

        lock (window)
        {
            var now = timeProvider.GetUtcNow();
            if (now - window.StartedAt >= Window)
            {
                window.StartedAt = now;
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
