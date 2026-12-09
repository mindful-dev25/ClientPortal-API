namespace ClientPortal.Application.Common.Security;

/// <summary>Names of the custom claims in the portal's access tokens. The one place they are spelled out.</summary>
public static class ClaimNames
{
    public const string ClientId = "client_id";
    public const string Username = "username";
    public const string Name = "name";
    public const string Email = "email";
    public const string IsAdmin = "is_admin";

    /// <summary>Legacy XML API authorization for the client. Leaves the token in Phase 5 (plan S5).</summary>
    public const string WmsApiKey = "wms_api_key";
}
