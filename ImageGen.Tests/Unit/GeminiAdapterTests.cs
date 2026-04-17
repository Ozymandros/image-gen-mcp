using System.Net;
using System.Text.Json;
using ImageGen.Infrastructure.Adapters;
using ImageGen.Tests.Helpers;
using Microsoft.Extensions.Logging.Abstractions;

namespace ImageGen.Tests.Unit;

public sealed class GeminiAdapterTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

    // A minimal valid Gemini Imagen predict response
    private static string GeminiImageJson(byte[]? imageBytes = null)
    {
        var b64 = Convert.ToBase64String(imageBytes ?? [1, 2, 3, 4]);
        return $$"""
            {
              "predictions": [
                {
                  "bytesBase64Encoded": "{{b64}}",
                  "mimeType": "image/png"
                }
              ]
            }
            """;
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("GEMINI_API_KEY", null);
        if (Directory.Exists(_tempDir)) Directory.Delete(_tempDir, recursive: true);
    }

    private GeminiAdapter BuildSut(FakeHttpMessageHandler handler)
    {
        Environment.SetEnvironmentVariable("GEMINI_API_KEY", "test-gemini-key");
        return new GeminiAdapter(
            HttpClientFactoryHelper.Create(handler),
            NullLogger<GeminiAdapter>.Instance);
    }

    // ── GenerateAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GenerateAsync_decodes_base64_and_saves_file()
    {
        byte[] expectedBytes = [0x89, 0x50, 0x4E, 0x47];
        var sut     = BuildSut(FakeHttpMessageHandler.Json(GeminiImageJson(expectedBytes)));
        var request = new GenerationRequest("a cat", OutputDirectory: _tempDir);

        var result = await sut.GenerateAsync(request);

        result.ProviderId.Should().Be("gemini");
        File.Exists(result.FilePath).Should().BeTrue();
        (await File.ReadAllBytesAsync(result.FilePath)).Should().Equal(expectedBytes);
    }

    [Fact]
    public async Task GenerateAsync_uses_default_model_when_none_specified()
    {
        HttpRequestMessage? captured = null;
        var handler = new FakeHttpMessageHandler(req =>
        {
            captured = req;
            return new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new System.Net.Http.StringContent(GeminiImageJson(),
                    System.Text.Encoding.UTF8, "application/json")
            };
        });

        var sut     = BuildSut(handler);
        var request = new GenerationRequest("test", OutputDirectory: _tempDir);

        await sut.GenerateAsync(request);

        captured!.RequestUri!.AbsolutePath.Should().Contain("imagen-3.0-generate-002");
    }

    [Fact]
    public async Task GenerateAsync_sends_aspect_ratio_in_parameters()
    {
        string? bodyJson = null;
        var handler = new FakeHttpMessageHandler(req =>
        {
            bodyJson = req.Content!.ReadAsStringAsync().GetAwaiter().GetResult();
            return new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new System.Net.Http.StringContent(GeminiImageJson(),
                    System.Text.Encoding.UTF8, "application/json")
            };
        });

        var sut     = BuildSut(handler);
        var request = new GenerationRequest("test", AspectRatio: "16:9", OutputDirectory: _tempDir);

        await sut.GenerateAsync(request);

        using var doc = JsonDocument.Parse(bodyJson!);
        doc.RootElement
           .GetProperty("parameters")
           .GetProperty("aspectRatio")
           .GetString()
           .Should().Be("16:9");
    }

    [Theory]
    [InlineData("2:3",  "3:4")]   // fallback mapping
    [InlineData("3:2",  "4:3")]
    [InlineData("21:9", "16:9")]
    public async Task GenerateAsync_maps_unsupported_aspect_ratios(string input, string expected)
    {
        string? bodyJson = null;
        var handler = new FakeHttpMessageHandler(req =>
        {
            bodyJson = req.Content!.ReadAsStringAsync().GetAwaiter().GetResult();
            return new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new System.Net.Http.StringContent(GeminiImageJson(),
                    System.Text.Encoding.UTF8, "application/json")
            };
        });

        var sut     = BuildSut(handler);
        var request = new GenerationRequest("test", AspectRatio: input, OutputDirectory: _tempDir);

        await sut.GenerateAsync(request);

        using var doc = JsonDocument.Parse(bodyJson!);
        doc.RootElement
           .GetProperty("parameters")
           .GetProperty("aspectRatio")
           .GetString()
           .Should().Be(expected);
    }

    [Fact]
    public async Task GenerateAsync_includes_api_key_in_url()
    {
        HttpRequestMessage? captured = null;
        var handler = new FakeHttpMessageHandler(req =>
        {
            captured = req;
            return new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new System.Net.Http.StringContent(GeminiImageJson(),
                    System.Text.Encoding.UTF8, "application/json")
            };
        });

        var sut     = BuildSut(handler);
        var request = new GenerationRequest("test", OutputDirectory: _tempDir);

        await sut.GenerateAsync(request);

        captured!.RequestUri!.Query.Should().Contain("key=test-gemini-key");
    }

    // ── Error mapping ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GenerateAsync_maps_429_to_RateLimitExceededException()
    {
        var sut     = BuildSut(FakeHttpMessageHandler.Error(HttpStatusCode.TooManyRequests, "quota exceeded"));
        var request = new GenerationRequest("test", OutputDirectory: _tempDir);

        var act = async () => await sut.GenerateAsync(request);
        await act.Should().ThrowAsync<RateLimitExceededException>();
    }

    [Fact]
    public async Task GenerateAsync_wraps_empty_predictions_in_DomainException()
    {
        var emptyJson = """{"predictions": []}""";
        var sut       = BuildSut(FakeHttpMessageHandler.Json(emptyJson));
        var request   = new GenerationRequest("test", OutputDirectory: _tempDir);

        var act = async () => await sut.GenerateAsync(request);
        await act.Should().ThrowAsync<DomainException>();
    }

    // ── GetUsageAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetUsageAsync_returns_null_credits_with_explanatory_note()
    {
        var sut = BuildSut(FakeHttpMessageHandler.Bytes([]));  // handler won't be called
        var bal = await sut.GetUsageAsync();

        bal.ProviderId.Should().Be("gemini");
        bal.Credits.Should().BeNull();
        bal.Note.Should().NotBeNullOrEmpty();
    }

    // ── Startup guard ─────────────────────────────────────────────────────────

    [Fact]
    public void Constructor_throws_when_GEMINI_API_KEY_is_missing()
    {
        Environment.SetEnvironmentVariable("GEMINI_API_KEY", null);
        var factory = HttpClientFactoryHelper.Create(FakeHttpMessageHandler.Bytes([]));

        var act = () => new GeminiAdapter(factory, NullLogger<GeminiAdapter>.Instance);
        act.Should().Throw<InvalidOperationException>().WithMessage("*GEMINI_API_KEY*");
    }

    // ── Metadata ─────────────────────────────────────────────────────────────

    [Fact]
    public void ProviderId_is_gemini()
    {
        Environment.SetEnvironmentVariable("GEMINI_API_KEY", "x");
        var sut = BuildSut(FakeHttpMessageHandler.Bytes([]));
        sut.ProviderId.Should().Be("gemini");
    }

    [Fact]
    public void SupportedModels_is_not_empty()
    {
        Environment.SetEnvironmentVariable("GEMINI_API_KEY", "x");
        var sut = BuildSut(FakeHttpMessageHandler.Bytes([]));
        sut.SupportedModels.Should().NotBeEmpty();
    }
}
