using ImageGen.Application.Factories;
using ImageGen.Domain.Models;

namespace ImageGen.Application.UseCases;

/// <summary>Returns the account balance for the selected provider.</summary>
public sealed class GetCreditsUseCase
{
    private readonly ProviderFactory _factory;

    public GetCreditsUseCase(ProviderFactory factory) => _factory = factory;

    public Task<AccountBalance> ExecuteAsync(string provider, CancellationToken ct = default)
        => _factory.Resolve(provider).GetUsageAsync(ct);
}
