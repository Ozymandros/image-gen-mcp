using FluentValidation;
using ImageGen.Domain.Models;

namespace ImageGen.Application.Validation;

/// <summary>
/// FluentValidation validator for <see cref="GenerationRequest"/>.
/// Runs before any HTTP call is made to avoid wasting API credits.
/// </summary>
public sealed class GenerationRequestValidator : AbstractValidator<GenerationRequest>
{
    // Aspect ratios accepted by at least one of the supported providers.
    private static readonly HashSet<string> ValidAspectRatios =
    [
        "1:1", "4:3", "3:4", "16:9", "9:16", "2:3", "3:2", "21:9", "9:21", "4:5", "5:4"
    ];

    public GenerationRequestValidator()
    {
        RuleFor(r => r.Prompt)
            .NotEmpty().WithMessage("Prompt must not be empty.")
            .MaximumLength(2000).WithMessage("Prompt must not exceed 2000 characters.");

        RuleFor(r => r.AspectRatio)
            .Must(ar => ValidAspectRatios.Contains(ar))
            .WithMessage(r =>
                $"'{r.AspectRatio}' is not a supported aspect ratio. " +
                $"Valid values: {string.Join(", ", ValidAspectRatios)}.");

        RuleFor(r => r.Steps)
            .InclusiveBetween(1, 150).WithMessage("Steps must be between 1 and 150.");

        RuleFor(r => r.Seed)
            .GreaterThanOrEqualTo(0).When(r => r.Seed.HasValue)
            .WithMessage("Seed must be a non-negative integer.");
    }
}
