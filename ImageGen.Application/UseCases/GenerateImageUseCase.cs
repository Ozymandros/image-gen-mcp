using FluentValidation;
using ImageGen.Application.Factories;
using ImageGen.Domain.Models;

namespace ImageGen.Application.UseCases;

/// <summary>
/// Orchestrates image generation:
/// validates the request → resolves the active provider → delegates to the adapter.
/// </summary>
public sealed class GenerateImageUseCase
{
    private readonly ProviderFactory _factory;
    private readonly IValidator<GenerationRequest> _validator;

    public GenerateImageUseCase(ProviderFactory factory, IValidator<GenerationRequest> validator)
    {
        _factory = factory;
        _validator = validator;
    }

    /// <summary>Validate, then generate an image with the selected backend.</summary>
    public async Task<GeneratedImage> ExecuteAsync(
        string provider,
        GenerationRequest request,
        CancellationToken ct = default)
    {
        var result = await _validator.ValidateAsync(request, ct);
        if (!result.IsValid)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.ErrorMessage));
            throw new ValidationException($"Invalid generation request: {errors}");
        }

        var adapter = _factory.Resolve(provider);
        return await adapter.GenerateAsync(request, ct);
    }
}
