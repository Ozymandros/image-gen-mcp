using ImageGen.Domain.Interfaces;
using ImageGen.Infrastructure.Adapters;
using ImageGen.Infrastructure.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace ImageGen.Infrastructure;

/// <summary>
/// Registers all infrastructure services: HTTP clients (with Polly resilience)
/// and the concrete <see cref="IImageProvider"/> adapters.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddImageGenInfrastructure(this IServiceCollection services)
    {
        // ── Resilient HTTP clients ────────────────────────────────────────────
        services
            .AddHttpClient(HttpClientNames.Stability)
            .AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts      = 3;
                options.Retry.UseJitter             = true;
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(90);
            });

        services
            .AddHttpClient(HttpClientNames.Gemini)
            .AddStandardResilienceHandler(options =>
            {
                options.Retry.MaxRetryAttempts      = 3;
                options.Retry.UseJitter             = true;
                options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(120);
            });

        // ── Provider adapters (all registered; ProviderFactory picks the active one) ──
        services.AddSingleton<IImageProvider, StabilityAdapter>();
        services.AddSingleton<IImageProvider, GeminiAdapter>();

        return services;
    }
}
