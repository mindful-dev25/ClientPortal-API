using System.ComponentModel.DataAnnotations;

namespace ClientPortal.Infrastructure.Options;

/// <summary>Cache lifetimes in seconds, section <c>MemCache</c> (the legacy name, kept for existing config files).</summary>
public sealed class CacheOptions
{
    public const string SectionName = "MemCache";

    /// <summary>Used by the legacy services only. HybridCache has no sliding expiration.</summary>
    [Range(1, 86_400)]
    public int SlidingTTL { get; set; } = 60;

    /// <summary>How long an entry lives in <see cref="Caching.HybridCacheService"/>.</summary>
    [Range(1, 86_400)]
    public int AbsoluteTTL { get; set; } = 3600;
}
