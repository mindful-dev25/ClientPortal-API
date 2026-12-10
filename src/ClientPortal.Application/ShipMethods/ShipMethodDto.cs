using System.Text.Json.Serialization;

namespace ClientPortal.Application.ShipMethods;

/// <summary>
/// A shipping method. The JSON names are PascalCase, as in v1, and are also the names the
/// <c>dbo.p_portal_get_ship_methods_json</c> procedure returns.
/// </summary>
/// <param name="ListValue">Display name of the ship method.</param>
/// <param name="ReferenceNum">Ship method code.</param>
public sealed record ShipMethodDto(
    [property: JsonPropertyName("ListValue")] string? ListValue,
    [property: JsonPropertyName("ReferenceNum")] string? ReferenceNum);
