using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

namespace ClientPortal_API.Utility.v1;

public static class RequestValidation
{
    /// <summary>
    /// True for <c>application/json</c> with or without parameters such as <c>; charset=utf-8</c>
    /// (plan item B4: the old check compared the whole header to the exact string).
    /// </summary>
    public static bool IsJsonContentType(StringValues contentType) =>
        MediaTypeHeaderValue.TryParse(contentType.ToString(), out var mediaType) &&
        string.Equals(mediaType.MediaType.Value, "application/json", StringComparison.OrdinalIgnoreCase);
}
