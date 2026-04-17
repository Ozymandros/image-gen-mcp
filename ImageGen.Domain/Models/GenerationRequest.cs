namespace ImageGen.Domain.Models;

/// <summary>
/// Provider-agnostic image generation request.
/// All fields map to common parameters supported by every backend.
/// </summary>
/// <param name="Prompt">Text description of the desired image. Must not be empty.</param>
/// <param name="AspectRatio">Target aspect ratio (e.g. "1:1", "16:9", "9:16", "4:3", "3:4").</param>
/// <param name="Steps">Number of diffusion steps. Providers may clamp this to their own valid range.</param>
/// <param name="Seed">Optional deterministic seed. <c>null</c> means random.</param>
/// <param name="Model">Provider-specific model name override. <c>null</c> uses the provider default.</param>
/// <param name="OutputDirectory">
/// Directory where the generated image will be saved.
/// Populated by the Application layer from runtime tool arguments.
/// </param>
public record GenerationRequest(
    string Prompt,
    string AspectRatio = "1:1",
    int Steps = 30,
    int? Seed = null,
    string? Model = null,
    string OutputDirectory = "generated-images"
);
