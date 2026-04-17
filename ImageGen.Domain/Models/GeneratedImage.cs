namespace ImageGen.Domain.Models;

/// <summary>Result returned by <see cref="Interfaces.IImageProvider.GenerateAsync"/>.</summary>
/// <param name="FilePath">Absolute path of the saved image file.</param>
/// <param name="ProviderId">Which backend produced this image (e.g. "stability", "gemini").</param>
/// <param name="ModelUsed">Concrete model/checkpoint that was used.</param>
/// <param name="Seed">The seed that was actually applied (may differ from requested seed).</param>
/// <param name="Format">Image file format (e.g. "png", "jpeg").</param>
public record GeneratedImage(
    string FilePath,
    string ProviderId,
    string ModelUsed,
    int? Seed,
    string Format = "png"
);
