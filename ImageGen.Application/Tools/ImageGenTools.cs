using System.ComponentModel;
using ImageGen.Application.Factories;
using ImageGen.Application.UseCases;
using ImageGen.Domain.Exceptions;
using ImageGen.Domain.Models;
using ModelContextProtocol.Server;

namespace ImageGen.Application.Tools;

/// <summary>
/// MCP tool surface for the Image Generation server.
/// All tools are provider-agnostic — the backend is selected via runtime parameters.
/// Logging goes to stderr; Console.Out is reserved for the MCP JSON-RPC protocol.
/// </summary>
[McpServerToolType]
public static class ImageGenTools
{
    // ──────────────────────────────────────────────────────────────────────────
    // image_gen_generate
    // ──────────────────────────────────────────────────────────────────────────

    [McpServerTool(Name = "image_gen_generate")]
    [Description("""
        Generates an image from a text prompt using the configured AI backend
        (Stability AI or Google Gemini Imagen) and saves it to disk.
        Returns the absolute file path of the saved image.
        """)]
    public static async Task<string> GenerateImage(
        GenerateImageUseCase useCase,

        [Description("Backend provider to use. Valid values: stability, gemini.")]
        string provider,

        [Description("Text description of the image to generate.")]
        string prompt,

        [Description("Aspect ratio. Supported: 1:1, 16:9, 9:16, 4:3, 3:4, 2:3, 3:2, 21:9, 9:21, 4:5, 5:4. Default: 1:1")]
        string aspect_ratio = "1:1",

        [Description("Number of diffusion steps (1-150). Default: 30")]
        int steps = 30,

        [Description("Optional deterministic seed. Omit for a random result.")]
        int? seed = null,

        [Description("Provider-specific model name override. Omit to use the provider default.")]
        string? model = null,

        [Description("Optional output directory path. Omit to use ./generated-images.")]
        string? output_path = null,

        CancellationToken cancellationToken = default)
    {
        var outputDir = string.IsNullOrWhiteSpace(output_path)
            ? Path.Combine(Directory.GetCurrentDirectory(), "generated-images")
            : output_path;

        var request = new GenerationRequest(
            Prompt: prompt,
            AspectRatio: aspect_ratio,
            Steps: steps,
            Seed: seed,
            Model: model,
            OutputDirectory: outputDir);

        try
        {
            var image = await useCase.ExecuteAsync(provider, request, cancellationToken);

            return $"""
                Image generated successfully.
                Provider : {image.ProviderId}
                Model    : {image.ModelUsed}
                Seed     : {(image.Seed.HasValue ? image.Seed.Value.ToString() : "random")}
                Format   : {image.Format}
                File     : {image.FilePath}
                """;
        }
        catch (DomainException ex)
        {
            return $"Error: {ex.Message}";
        }
        catch (FluentValidation.ValidationException ex)
        {
            return $"Validation error: {ex.Message}";
        }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // image_gen_get_credits
    // ──────────────────────────────────────────────────────────────────────────

    [McpServerTool(Name = "image_gen_get_credits")]
    [Description("Returns remaining credits or quota information for the active image generation provider.")]
    public static async Task<string> GetCredits(
        GetCreditsUseCase useCase,
        [Description("Backend provider to use. Valid values: stability, gemini.")]
        string provider,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var balance = await useCase.ExecuteAsync(provider, cancellationToken);

            var creditsLine = balance.Credits.HasValue
                ? $"{balance.Credits:F2} {balance.Unit}"
                : "N/A";

            return $"""
                Provider : {balance.ProviderId}
                Credits  : {creditsLine}
                {(balance.Note is not null ? "Note     : " + balance.Note : string.Empty)}
                """.Trim();
        }
        catch (DomainException ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    // ──────────────────────────────────────────────────────────────────────────
    // image_gen_info
    // ──────────────────────────────────────────────────────────────────────────

    [McpServerTool(Name = "image_gen_info")]
    [Description("Returns metadata for the selected backend and common output defaults.")]
    public static string GetInfo(
        ProviderFactory factory,
        [Description("Backend provider to use. Valid values: stability, gemini.")]
        string provider,
        [Description("Optional output directory path that would be used for generation.")]
        string? output_path = null)
    {
        try
        {
            var adapter = factory.Resolve(provider);
            var models = string.Join(", ", adapter.SupportedModels);
            var outputDir = string.IsNullOrWhiteSpace(output_path)
                ? Path.Combine(Directory.GetCurrentDirectory(), "generated-images")
                : output_path;

            return $"""
                Active provider : {adapter.DisplayName} ({adapter.ProviderId})
                Supported models: {models}
                Output directory: {outputDir}
                """;
        }
        catch (InvalidOperationException ex)
        {
            return $"Configuration error: {ex.Message}";
        }
    }
}
