using FluentValidation;
using ImageGen.Application.Factories;
using ImageGen.Application.UseCases;
using ImageGen.Application.Validation;
using ImageGen.Domain.Models;
using Microsoft.Extensions.DependencyInjection;

namespace ImageGen.Application;

/// <summary>
/// Registers Application-layer services: use cases, the provider factory, and validators.
/// Call this after <c>AddImageGenInfrastructure</c> so all <see cref="Domain.Interfaces.IImageProvider"/>
/// implementations are already in the container when <see cref="ProviderFactory"/> is first resolved.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddImageGenApplication(this IServiceCollection services)
    {
        services.AddSingleton<ProviderFactory>();
        services.AddSingleton<IValidator<GenerationRequest>, GenerationRequestValidator>();
        services.AddSingleton<GenerateImageUseCase>();
        services.AddSingleton<GetCreditsUseCase>();

        return services;
    }
}
