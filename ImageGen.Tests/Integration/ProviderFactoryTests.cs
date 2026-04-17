using Microsoft.Extensions.DependencyInjection;

namespace ImageGen.Tests.Integration;

/// <summary>
/// Verifies that <see cref="ProviderFactory"/> correctly selects adapters
/// based on the provider key parameter.
/// </summary>
public sealed class ProviderFactoryTests
{
    private static ServiceProvider BuildServiceProvider()
    {
        var stability = Substitute.For<IImageProvider>();
        stability.ProviderId.Returns("stability");

        var gemini = Substitute.For<IImageProvider>();
        gemini.ProviderId.Returns("gemini");

        var services = new ServiceCollection();
        services.AddSingleton<IImageProvider>(stability);
        services.AddSingleton<IImageProvider>(gemini);
        return services.BuildServiceProvider();
    }

    [Theory]
    [InlineData("stability")]
    [InlineData("STABILITY")]   // case-insensitive
    public void Resolves_stability_when_provider_is_stability(string providerKey)
    {
        var factory  = new ProviderFactory(BuildServiceProvider());
        var provider = factory.Resolve(providerKey);
        provider.ProviderId.Should().Be("stability");
    }

    [Theory]
    [InlineData("gemini")]
    [InlineData("Gemini")]
    public void Resolves_gemini_when_provider_is_gemini(string providerKey)
    {
        var factory  = new ProviderFactory(BuildServiceProvider());
        var provider = factory.Resolve(providerKey);
        provider.ProviderId.Should().Be("gemini");
    }

    [Fact]
    public void Throws_when_provider_is_not_set()
    {
        var factory = new ProviderFactory(BuildServiceProvider());
        var act     = () => factory.Resolve(string.Empty);
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*Provider is required*");
    }

    [Fact]
    public void Throws_when_provider_is_unknown()
    {
        var factory = new ProviderFactory(BuildServiceProvider());
        var act     = () => factory.Resolve("midjourney");
        act.Should().Throw<InvalidOperationException>()
           .WithMessage("*midjourney*");
    }
}
