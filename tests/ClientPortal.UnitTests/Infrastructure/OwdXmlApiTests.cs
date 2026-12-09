using System.Net;
using System.Text;
using System.Xml;
using ClientPortal.Application.Common.Exceptions;
using ClientPortal.Infrastructure.LegacyXmlApi;
using ClientPortal.Infrastructure.Options;
using Microsoft.Extensions.Logging.Abstractions;
using MicrosoftOptions = Microsoft.Extensions.Options.Options;

namespace ClientPortal.UnitTests.Infrastructure;

public sealed class OwdXmlApiTests
{
    private const string Success = "<OWD_API_RESPONSE results=\"SUCCESS\"><OWD_ORDER_HOLD_RESPONSE /></OWD_API_RESPONSE>";

    [Fact]
    public async Task Request_envelope_is_identical_to_the_legacy_services()
    {
        // The legacy XmlOrderService code, verbatim apart from the variable values.
        var legacy = new StringBuilder();
        await using (var writer = XmlWriter.Create(legacy, new XmlWriterSettings { Async = true }))
        {
            await writer.WriteStartDocumentAsync();
            writer.WriteStartElement("OWD_API_REQUEST");
            writer.WriteAttributeString("api_version", "2.9");
            writer.WriteAttributeString("client_id", "7");
            writer.WriteAttributeString("client_authorization", "auth&key");
            writer.WriteStartElement("OWD_ORDER_HOLD_REQUEST");
            writer.WriteAttributeString("clientOrderId", "1234");
            await writer.WriteEndElementAsync();
            await writer.WriteEndElementAsync();
            await writer.WriteEndDocumentAsync();
        }

        var built = OwdXmlRequest.Build("2.9", "7", "auth&key", w =>
        {
            w.WriteStartElement("OWD_ORDER_HOLD_REQUEST");
            w.WriteAttributeString("clientOrderId", "1234");
            w.WriteEndElement();
        });

        Assert.Equal(legacy.ToString(), built);
        Assert.StartsWith("<?xml version=\"1.0\" encoding=\"utf-16\"?><OWD_API_REQUEST api_version=\"2.9\"", built);
    }

    [Fact]
    public void Success_responses_are_returned_parsed()
    {
        var document = OwdXmlResponse.EnsureSuccess(Success);

        Assert.Equal("OWD_API_RESPONSE", document.Root!.Name.LocalName);
    }

    [Theory]
    [InlineData("Order 1234 not found")]
    [InlineData("SKU does not exist")]
    public void Not_found_errors_become_NotFoundException(string message)
    {
        var ex = Assert.Throws<NotFoundException>(() => OwdXmlResponse.EnsureSuccess(ErrorResponse(message)));

        Assert.Equal(message, ex.Message);
    }

    [Fact]
    public void Other_errors_become_RequestValidationException()
    {
        var ex = Assert.Throws<RequestValidationException>(() => OwdXmlResponse.EnsureSuccess(ErrorResponse("Order already shipped")));

        Assert.Equal("Order already shipped", ex.Message);
    }

    [Fact]
    public void Error_without_a_message_gets_a_generic_one()
    {
        var ex = Assert.Throws<RequestValidationException>(() =>
            OwdXmlResponse.EnsureSuccess("<OWD_API_RESPONSE results=\"ERROR\" />"));

        Assert.Equal("The XML API rejected the request.", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("<html>Bad gateway</html>")]
    [InlineData("not xml at all")]
    public void Responses_that_are_not_OWD_responses_become_ExternalServiceException(string body)
    {
        Assert.Throws<ExternalServiceException>(() => OwdXmlResponse.EnsureSuccess(body));
    }

    [Fact]
    public async Task Client_posts_the_envelope_as_xml_to_the_base_address()
    {
        var handler = new StubHandler((_, _) => Task.FromResult(Text(HttpStatusCode.OK, Success)));
        var client = CreateClient(handler);

        var document = await client.SendAsync("7", "key", w => w.WriteElementString("OWD_ORDER_HOLD_REQUEST", string.Empty));

        Assert.NotNull(document.Root);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal(new Uri("https://xml.tests.invalid/api/"), request.RequestUri);
        Assert.Equal("text/xml", request.ContentType);
        Assert.Contains("client_id=\"7\"", request.Body);
        Assert.Contains("<OWD_ORDER_HOLD_REQUEST", request.Body);
    }

    [Fact]
    public async Task Http_errors_become_ExternalServiceException()
    {
        var client = CreateClient(new StubHandler((_, _) => Task.FromResult(Text(HttpStatusCode.ServiceUnavailable, "down"))));

        await Assert.ThrowsAsync<ExternalServiceException>(() => client.SendAsync("7", "key", _ => { }));
    }

    [Fact]
    public async Task Connection_failures_and_timeouts_become_ExternalServiceException()
    {
        var refused = CreateClient(new StubHandler((_, _) => throw new HttpRequestException("refused")));
        var timedOut = CreateClient(new StubHandler((_, _) => throw new TaskCanceledException("timeout")));

        await Assert.ThrowsAsync<ExternalServiceException>(() => refused.SendAsync("7", "key", _ => { }));
        await Assert.ThrowsAsync<ExternalServiceException>(() => timedOut.SendAsync("7", "key", _ => { }));
    }

    [Fact]
    public async Task Caller_cancellation_is_not_reported_as_an_upstream_failure()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var client = CreateClient(new StubHandler((_, token) => Task.FromCanceled<HttpResponseMessage>(token)));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.SendAsync("7", "key", _ => { }, cts.Token));
    }

    [Fact]
    public async Task Upstream_errors_in_the_body_keep_their_type()
    {
        var client = CreateClient(new StubHandler((_, _) => Task.FromResult(Text(HttpStatusCode.OK, ErrorResponse("Order 1 not found")))));

        await Assert.ThrowsAsync<NotFoundException>(() => client.SendAsync("7", "key", _ => { }));
    }

    private static string ErrorResponse(string message) =>
        $"<OWD_API_RESPONSE results=\"ERROR\" error_response=\"{message}\" />";

    private static HttpResponseMessage Text(HttpStatusCode status, string body) =>
        new(status) { Content = new StringContent(body, Encoding.UTF8, "text/xml") };

    private static IOwdXmlApiClient CreateClient(StubHandler handler)
    {
        var options = new XmlApiOptions { HostUrl = "https://xml.tests.invalid/api/", AuthKey = "k" };
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri(options.HostUrl) };

        return new OwdXmlApiClient(httpClient, MicrosoftOptions.Create(options), NullLogger<OwdXmlApiClient>.Instance);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        public List<(HttpMethod Method, Uri? RequestUri, string? ContentType, string Body)> Requests { get; } = new();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add((request.Method, request.RequestUri, request.Content?.Headers.ContentType?.MediaType, body));
            return await respond(request, cancellationToken);
        }
    }
}
