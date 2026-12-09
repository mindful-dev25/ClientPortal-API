using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ClientPortal.IntegrationTests.Infrastructure;

public static class HttpTestExtensions
{
    private static readonly JsonSerializerOptions WebJson = new(JsonSerializerDefaults.Web);

    /// <summary>An HTTP client that sends a valid bearer token for <paramref name="clientId"/>.</summary>
    public static HttpClient CreateClientFor(this ClientPortalApiFactory factory, int clientId, string username = TestTokens.DefaultUsername)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestTokens.For(clientId, username));
        return client;
    }

    /// <summary>
    /// JSON request body. The default media type is exactly <c>application/json</c>, with no charset,
    /// because several actions currently reject anything else (plan item B4).
    /// </summary>
    public static StringContent Json(object body, string mediaType = "application/json")
    {
        var content = new StringContent(JsonSerializer.Serialize(body, WebJson));
        content.Headers.ContentType = MediaTypeHeaderValue.Parse(mediaType);
        return content;
    }

    public static async Task<JsonElement> ReadJsonAsync(this HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    public static async Task<ErrorBody> ReadErrorAsync(this HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ErrorBody>(text, WebJson)
               ?? throw new InvalidOperationException($"Response body is not an error body: {text}");
    }

    /// <summary>
    /// Asserts the request was refused for lack of access. The exact code (401, 403 or 404)
    /// is an open choice for the client-isolation work, so any of them passes.
    /// </summary>
    public static void AssertAccessDenied(this HttpResponseMessage response)
    {
        Assert.True(
            response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden or HttpStatusCode.NotFound,
            $"Expected 401, 403 or 404 but got {(int)response.StatusCode} {response.StatusCode}.");
    }
}

/// <summary>The error body every controller returns today: <c>{ "errorResponses": [ ... ] }</c>.</summary>
public sealed record ErrorBody(ErrorItem[] ErrorResponses);

public sealed record ErrorItem(string? ErrorCode, string? ErrorMessage, string? ErrorDetails, string? ErrorInfoUrl);
