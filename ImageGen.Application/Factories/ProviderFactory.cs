using ImageGen.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ImageGen.Application.Factories;

/// <summary>
/// Resolves an <see cref="IImageProvider"/> by provider key supplied at runtime.
/// </summary>
public sealed class ProviderFactory
{
    private readonly IServiceProvider _services;

    public ProviderFactory(IServiceProvider services)
    {
        _services = services;
    }

    /// <summary>Returns the configured <see cref="IImageProvider"/> for the provided key.</summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown if <paramref name="providerKey"/> is missing, or if no registered adapter matches the value.
    /// </exception>
    public IImageProvider Resolve(string providerKey)
    {
        var normalizedProviderKey = providerKey?.Trim().ToLowerInvariant();

        if (string.IsNullOrEmpty(normalizedProviderKey))
            throw new InvalidOperationException(
                "Provider is required. Valid values: stability, gemini.");

        var all = _services.GetServices<IImageProvider>().ToList();
        var match = all.FirstOrDefault(p =>
            p.ProviderId.Equals(normalizedProviderKey, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            var known = string.Join(", ", all.Select(p => p.ProviderId));
            throw new InvalidOperationException(
                $"No adapter registered for provider='{normalizedProviderKey}'. " +
                $"Known providers: {known}.");
        }

        return match;
    }
}
