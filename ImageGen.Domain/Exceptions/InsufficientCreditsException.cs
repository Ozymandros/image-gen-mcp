namespace ImageGen.Domain.Exceptions;

/// <summary>
/// Thrown when the provider rejects a request because the account has insufficient credits/quota.
/// Maps to HTTP 402 / provider-specific credit errors.
/// </summary>
public sealed class InsufficientCreditsException : DomainException
{
    public string ProviderId { get; }

    public InsufficientCreditsException(string providerId, string? detail = null)
        : base($"[{providerId}] Insufficient credits.{(detail is null ? string.Empty : " " + detail)}")
    {
        ProviderId = providerId;
    }
}
