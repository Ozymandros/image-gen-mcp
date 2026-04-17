using System.Net;
using System.Net.Http;

namespace ImageGen.Tests.Helpers;

/// <summary>
/// Test helper: intercepts HTTP calls without hitting the network.
/// </summary>
internal sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

    public FakeHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        => _responder = responder;

    /// <summary>Returns a 200 OK with <paramref name="jsonBody"/> as content.</summary>
    public static FakeHttpMessageHandler Json(string jsonBody, HttpStatusCode status = HttpStatusCode.OK)
        => new(_ => new HttpResponseMessage(status)
        {
            Content = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json")
        });

    /// <summary>Returns a 200 OK with raw <paramref name="bytes"/> as content.</summary>
    public static FakeHttpMessageHandler Bytes(byte[] bytes, HttpStatusCode status = HttpStatusCode.OK)
        => new(_ => new HttpResponseMessage(status)
        {
            Content = new ByteArrayContent(bytes)
        });

    /// <summary>Returns a fixed status with an optional text body — useful for error-path tests.</summary>
    public static FakeHttpMessageHandler Error(HttpStatusCode status, string body = "")
        => new(_ => new HttpResponseMessage(status)
        {
            Content = new StringContent(body)
        });

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
        => Task.FromResult(_responder(request));
}
