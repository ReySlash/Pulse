namespace api.src.Modules.Projects.Domain.ValueObjects;

public sealed record ProductionHealthUrl
{
    public string Value { get; }

    private ProductionHealthUrl(string value) => Value = value;

    public static ProductionHealthUrl Create(string healthUrl)
    {
        ArgumentNullException.ThrowIfNull(healthUrl);
        var normalized = healthUrl.Trim();
        if (!Uri.TryCreate(normalized, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps ||
            string.IsNullOrWhiteSpace(uri.Host) || !string.IsNullOrEmpty(uri.UserInfo) || IsDisallowedHost(uri.Host))
        {
            throw new ArgumentException("Production health URL must be a public absolute HTTPS URL without user information.", nameof(healthUrl));
        }

        return new ProductionHealthUrl(uri.AbsoluteUri);
    }

    public override string ToString() => Value;

    private static bool IsDisallowedHost(string host)
    {
        if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase) || host.EndsWith(".local", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (!System.Net.IPAddress.TryParse(host, out var address)) return false;
        if (System.Net.IPAddress.IsLoopback(address)) return true;

        var bytes = address.GetAddressBytes();
        return address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork
            ? bytes[0] == 10 || (bytes[0] == 172 && bytes[1] is >= 16 and <= 31) || (bytes[0] == 192 && bytes[1] == 168) || bytes[0] == 169 && bytes[1] == 254
            : address.IsIPv6LinkLocal || address.IsIPv6SiteLocal || address.IsIPv6UniqueLocal;
    }
}
