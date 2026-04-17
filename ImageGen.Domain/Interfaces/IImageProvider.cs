using ImageGen.Domain.Models;
namespace ImageGen.Domain.Interfaces;

/// <summary>
/// Port that every image-generation backend must implement.
/// Infrastructure adapters (Stability, Gemini, …) are the only
/// types that depend on this interface.
/// </summary>
public interface IImageProvider
{
    /// <summary>Unique, lowercase provider key used in tool parameters (e.g. "stability", "gemini").</summary>
    string ProviderId { get; }

    /// <summary>Display name shown in tool responses.</summary>
    string DisplayName { get; }

    /// <summary>Models exposed by this provider. Used by <c>image_gen_info</c>.</summary>
    IReadOnlyList<string> SupportedModels { get; }

    /// <summary>Generate an image and persist it to disk. Returns metadata about the saved file.</summary>
    Task<GeneratedImage> GenerateAsync(GenerationRequest request, CancellationToken ct = default);

    /// <summary>Return credit / quota information for the active API key.</summary>
    Task<AccountBalance> GetUsageAsync(CancellationToken ct = default);
}
