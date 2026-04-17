using System.Net;
using ImageGen.Infrastructure.Adapters;
using ImageGen.Tests.Helpers;
using Microsoft.Extensions.Logging.Abstractions;

namespace ImageGen.Tests.Unit;

public sealed class StabilityAdapterTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("STABILITY_API_KEY", null);
        if (Directory.Exists(_tempDir)) Directory.Delete(_tempDir, recursive: true);
    }

    private StabilityAdapter BuildSut(FakeHttpMessageHandler handler)
    {
        Environment.SetEnvironmentVariable("STABILITY_API_KEY", "test-key");
        return new StabilityAdapter(
            HttpClientFactoryHelper.Create(handler),
            NullLogger<StabilityAdapter>.Instance);
    }

    // ── GenerateAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GenerateAsync_saves_file_and_returns_GeneratedImage()
    {
        byte[] fakePng = [0x89, 0x50, 0x4E, 0x47]; // PNG magic bytes
        var sut     = BuildSut(FakeHttpMessageHandler.Bytes(fakePng));
        var request = new GenerationRequest("a sunset", OutputDirectory: _tempDir);

        var result = await sut.GenerateAsync(request);

        result.ProviderId.Should().Be("stability");
        File.Exists(result.FilePath).Should().BeTrue();
        (await File.ReadAllBytesAsync(result.FilePath)).Should().Equal(fakePng);
    }

    [Fact]
    public async Task GenerateAsync_passes_seed_to_request()
    {
        string? capturedBody = null;
        var handler = new FakeHttpMessageHandler(req =>
        {
            capturedBody = req.Content?.ReadAsStringAsync().GetAwaiter().GetResult();
            return new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new System.Net.Http.ByteArrayContent([1, 2, 3])
            };
        });

        var sut     = BuildSut(handler);
        var request = new GenerationRequest("test", Seed: 12345, OutputDirectory: _tempDir);

        await sut.GenerateAsync(request);

        capturedBody.Should().NotBeNull();
        capturedBody.Should().Contain("12345");
    }

    [Fact]
    public async Task GenerateAsync_uses_sd3_endpoint_for_sd3_models()
    {
        HttpRequestMessage? captured = null;
        var handler = new FakeHttpMessageHandler(req =>
        {
            captured = req;
            return new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new System.Net.Http.ByteArrayContent([1])
            };
        });

        var sut     = BuildSut(handler);
        var request = new GenerationRequest("test", Model: "sd3-large", OutputDirectory: _tempDir);

        await sut.GenerateAsync(request);

        captured!.RequestUri!.AbsolutePath.Should().Contain("sd3");
    }

    [Fact]
    public async Task GenerateAsync_uses_core_endpoint_for_core_model()
    {
        HttpRequestMessage? captured = null;
        var handler = new FakeHttpMessageHandler(req =>
        {
            captured = req;
            return new System.Net.Http.HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new System.Net.Http.ByteArrayContent([1])
            };
        });

        var sut     = BuildSut(handler);
        var request = new GenerationRequest("test", Model: "core", OutputDirectory: _tempDir);

        await sut.GenerateAsync(request);

        captured!.RequestUri!.AbsolutePath.Should().Contain("core");
    }

    // ── Error mapping ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GenerateAsync_maps_429_to_RateLimitExceededException()
    {
        var sut     = BuildSut(FakeHttpMessageHandler.Error(HttpStatusCode.TooManyRequests, "rate limited"));
        var request = new GenerationRequest("test", OutputDirectory: _tempDir);

        var act = async () => await sut.GenerateAsync(request);
        await act.Should().ThrowAsync<RateLimitExceededException>();
    }

    [Fact]
    public async Task GenerateAsync_maps_402_to_InsufficientCreditsException()
    {
        var sut     = BuildSut(FakeHttpMessageHandler.Error(HttpStatusCode.PaymentRequired, "no credits"));
        var request = new GenerationRequest("test", OutputDirectory: _tempDir);

        var act = async () => await sut.GenerateAsync(request);
        await act.Should().ThrowAsync<InsufficientCreditsException>();
    }

    [Fact]
    public async Task GenerateAsync_wraps_other_errors_in_DomainException()
    {
        var sut     = BuildSut(FakeHttpMessageHandler.Error(HttpStatusCode.InternalServerError, "oops"));
        var request = new GenerationRequest("test", OutputDirectory: _tempDir);

        var act = async () => await sut.GenerateAsync(request);
        await act.Should().ThrowAsync<DomainException>();
    }

    // ── GetUsageAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetUsageAsync_returns_credits_from_balance_endpoint()
    {
        var sut  = BuildSut(FakeHttpMessageHandler.Json("""{"credits":123.45}"""));
        var bal  = await sut.GetUsageAsync();

        bal.ProviderId.Should().Be("stability");
        bal.Credits.Should().Be(123.45m);
        bal.Unit.Should().Be("credits");
    }

    // ── Startup guard ─────────────────────────────────────────────────────────

    [Fact]
    public void Constructor_throws_when_STABILITY_API_KEY_is_missing()
    {
        Environment.SetEnvironmentVariable("STABILITY_API_KEY", null);
        var factory = HttpClientFactoryHelper.Create(FakeHttpMessageHandler.Bytes([]));

        var act = () => new StabilityAdapter(factory, NullLogger<StabilityAdapter>.Instance);
        act.Should().Throw<InvalidOperationException>().WithMessage("*STABILITY_API_KEY*");
    }
}
