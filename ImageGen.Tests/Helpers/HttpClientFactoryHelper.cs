using System.Net.Http;

namespace ImageGen.Tests.Helpers;

/// <summary>Creates a test <see cref="IHttpClientFactory"/> backed by a <see cref="FakeHttpMessageHandler"/>.</summary>
internal static class HttpClientFactoryHelper
{
    public static IHttpClientFactory Create(FakeHttpMessageHandler handler)
    {
        var client  = new HttpClient(handler);
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(Arg.Any<string>()).Returns(client);
        return factory;
    }
}
