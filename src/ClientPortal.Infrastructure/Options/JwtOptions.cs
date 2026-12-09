using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClientPortal.Infrastructure.Options;

/// <summary>Access-token signing settings, section <c>JWT</c>. Checked when the app starts.</summary>
public sealed class JwtOptions : IValidatableObject
{
    public const string SectionName = "JWT";

    /// <summary>HMAC-SHA256 key. Microsoft.IdentityModel rejects keys under 256 bits, so at least 32 bytes.</summary>
    [Required]
    public string Key { get; set; } = string.Empty;

    /// <summary>Not validated yet (plan S6, Phase 5).</summary>
    public string? Issuer { get; set; }

    /// <summary>Not validated yet (plan S6, Phase 5).</summary>
    public string? Audience { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Encoding.UTF8.GetByteCount(Key) < 32)
        {
            yield return new ValidationResult("JWT:Key must be at least 32 bytes (256 bits) long.", new[] { nameof(Key) });
        }
    }
}
