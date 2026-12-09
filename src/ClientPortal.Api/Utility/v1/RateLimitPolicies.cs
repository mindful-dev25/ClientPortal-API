namespace ClientPortal_API.Utility.v1;

/// <summary>Rate-limiting policy names, configured in Program.cs.</summary>
public static class RateLimitPolicies
{
    /// <summary>
    /// Login and token refresh: <c>RateLimiting:Auth:PermitLimit</c> requests (default 20) per
    /// <c>RateLimiting:Auth:WindowSeconds</c> (default 60) per client IP. Over the limit: 429.
    /// </summary>
    public const string Auth = "auth";
}
