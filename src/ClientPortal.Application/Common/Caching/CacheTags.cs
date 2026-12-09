namespace ClientPortal.Application.Common.Caching;

/// <summary>Cache tags. Always scoped to one client, so one client's writes never evict another's data.</summary>
public static class CacheTags
{
    /// <summary>Everything cached for the client.</summary>
    public static string Client(int clientId) => $"client:{clientId}";

    /// <summary>Data that changes when the client's ASNs change: ASN grid, ASN widget, dashboards.</summary>
    public static string ClientAsns(int clientId) => $"client:{clientId}:asn";

    /// <summary>Data that changes when the client's orders change.</summary>
    public static string ClientOrders(int clientId) => $"client:{clientId}:orders";

    /// <summary>Data that changes when the client's inventory changes.</summary>
    public static string ClientInventory(int clientId) => $"client:{clientId}:inventory";
}
