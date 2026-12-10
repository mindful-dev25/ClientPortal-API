using System.Text.Json.Serialization;

namespace ClientPortal.Application.Facilities;

/// <summary>
/// A warehouse facility. The JSON names are PascalCase, as in v1, and are also the names the
/// <c>dbo.p_portal_get_facilities_json</c> procedure returns.
/// </summary>
public sealed record FacilityDto(
    [property: JsonPropertyName("Code")] string? Code,
    [property: JsonPropertyName("Display")] string? Display);
