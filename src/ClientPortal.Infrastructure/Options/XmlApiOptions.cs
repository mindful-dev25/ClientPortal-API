using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;

namespace ClientPortal.Infrastructure.Options;

/// <summary>OWD XML API settings, section <c>XMLAPI</c>. Checked when the app starts.</summary>
public sealed class XmlApiOptions
{
    public const string SectionName = "XMLAPI";

    [Required]
    [Url]
    [ConfigurationKeyName("HOST_URL")]
    public string HostUrl { get; set; } = string.Empty;

    /// <summary>Key for the legacy Blowfish client authorization.</summary>
    [Required]
    public string AuthKey { get; set; } = string.Empty;

    /// <summary>Optional SHA-256 thumbprint of a certificate to accept even if it is not publicly trusted (plan S3).</summary>
    public string? PinnedCertificateSha256 { get; set; }

    /// <summary>The <c>api_version</c> sent in every request envelope.</summary>
    [Required]
    public string ApiVersion { get; set; } = "2.9";

    /// <summary>Per-request timeout for <see cref="LegacyXmlApi.IOwdXmlApiClient"/>.</summary>
    [Range(1, 600)]
    public int TimeoutSeconds { get; set; } = 60;
}
