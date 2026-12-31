namespace Haven.Application.Configuration;

public class NetworkOptions
{
    public const string SectionName = "network";
    public List<string> Domains { get; set; } = [];
    public int Port { get; set; } = 8080;
    public bool EnableTls { get; set; } = false;

    /// <summary>
    /// Public base URL that inbound webhooks are reached on (e.g. https://deploy.example.com), for when
    /// it differs from the domain Haven itself is accessed through. Falls back to <see cref="BuildHost"/>.
    /// </summary>
    public string? WebhookBaseUrl { get; set; }

    /// <summary>
    /// IPv4 CIDR block Haven carves per-environment /24 Docker networks out of. Deliberately outside
    /// Docker's own auto-allocation pools (172.17-31.0.0/16, 192.168.0.0/16); change it if it clashes
    /// with your LAN or VPN.
    /// </summary>
    public string SubnetPool { get; set; } = "10.240.0.0/12";

    /// <summary>
    /// Automatically recreate Haven networks whose Docker subnet lies outside <see cref="SubnetPool"/>
    /// once nothing is attached to them. Networks in use are only reported, never touched.
    /// </summary>
    public bool AutoRepairIdleNetworks { get; set; } = true;

    /// <summary>
    /// Remove Docker networks carrying Haven's managed label that no Haven network record refers to
    /// anymore, once older than <see cref="OrphanNetworkGracePeriodHours"/>. Off by default; the health
    /// report still lists them.
    /// </summary>
    public bool RemoveOrphanedDockerNetworks { get; set; } = false;

    public int OrphanNetworkGracePeriodHours { get; set; } = 24;

    public string? BuildHost()
    {
        if (Domains.Count == 0)
            return null;

        var domain = Domains[0];

        if (domain.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            domain.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return domain.TrimEnd('/');

        var scheme = EnableTls ? "https" : "http";
        var defaultPort = EnableTls ? 443 : 80;
        return Port != defaultPort ? $"{scheme}://{domain}:{Port}" : $"{scheme}://{domain}";
    }

    /// <summary>
    /// Builds the URL external callers should use for a webhook route. Returns the relative route when
    /// neither <see cref="WebhookBaseUrl"/> nor a domain is configured.
    /// </summary>
    public string BuildWebhookUrl(string route)
    {
        var path = $"/{route.TrimStart('/')}";

        if (string.IsNullOrWhiteSpace(WebhookBaseUrl))
            return $"{BuildHost()}{path}";

        var baseUrl = WebhookBaseUrl.Trim().TrimEnd('/');
        if (!baseUrl.Contains("://", StringComparison.Ordinal))
            baseUrl = $"https://{baseUrl}";

        return $"{baseUrl}{path}";
    }

    public string BuildEndpointRoute(string route)
    {
        var host = BuildHost();
        if (host == null)
            throw new InvalidOperationException("No domain is configured.");

        return $"{host}/{route.TrimStart('/')}";
    }
}