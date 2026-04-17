using FluentValidation;
using ImageGen.Application.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace ImageGen.Tests.Unit;

public sealed class GenerateImageUseCaseTests
{
    // ── Helpers ───────────────────────────────────────────────────────────────

    private static (GenerateImageUseCase useCase, IImageProvider provider) BuildSut(
        string providerId = "stability")
    {
        var provider = Substitute.For<IImageProvider>();
        provider.ProviderId.Returns(providerId);

        var services = new ServiceCollection();
        services.AddSingleton<IImageProvider>(provider);
        var sp = services.BuildServiceProvider();

        var factory   = new ProviderFactory(sp);
        var validator = new GenerationRequestValidator();
        var useCase   = new GenerateImageUseCase(factory, validator);

        return (useCase, provider);
    }

    // ── Tests ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Valid_request_delegates_to_provider()
    {
        var (useCase, provider) = BuildSut();

        var request  = new GenerationRequest("a sunset", "1:1");
        var expected = new GeneratedImage("/tmp/img.png", "stability", "sd3-large", null);
        provider.GenerateAsync(request, Arg.Any<CancellationToken>()).Returns(expected);

        var result = await useCase.ExecuteAsync("stability", request);

        result.Should().Be(expected);
        await provider.Received(1).GenerateAsync(request, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Invalid_request_throws_ValidationException_before_calling_provider()
    {
        var (useCase, provider) = BuildSut();
        var request = new GenerationRequest(""); // empty prompt → invalid

        var act = async () => await useCase.ExecuteAsync("stability", request);

        await act.Should().ThrowAsync<ValidationException>();
        await provider.DidNotReceive().GenerateAsync(Arg.Any<GenerationRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DomainException_from_provider_propagates_unchanged()
    {
        var (useCase, provider) = BuildSut();
        var request = new GenerationRequest("a cat");

        provider
            .GenerateAsync(Arg.Any<GenerationRequest>(), Arg.Any<CancellationToken>())
            .Returns<GeneratedImage>(_ => throw new RateLimitExceededException("stability"));

        var act = async () => await useCase.ExecuteAsync("stability", request);
        await act.Should().ThrowAsync<RateLimitExceededException>();
    }
}
