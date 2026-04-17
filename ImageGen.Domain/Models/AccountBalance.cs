namespace ImageGen.Domain.Models;

/// <summary>
/// Credit / quota information returned by <see cref="Interfaces.IImageProvider.GetUsageAsync"/>.
/// Providers that do not expose a credit endpoint (e.g. Gemini) return <c>null</c> credits
/// with an explanatory <see cref="Note"/>.
/// </summary>
/// <param name="ProviderId">Backend that reported this balance.</param>
/// <param name="Credits">Remaining credits, or <c>null</c> if not applicable.</param>
/// <param name="Unit">Unit label, e.g. "credits", "USD".</param>
/// <param name="Note">Optional human-readable note (e.g. "Billed per request — no credit endpoint available.").</param>
public record AccountBalance(
    string ProviderId,
    decimal? Credits,
    string Unit = "credits",
    string? Note = null
);
