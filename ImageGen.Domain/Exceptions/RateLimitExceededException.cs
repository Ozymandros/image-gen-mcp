namespace ImageGen.Domain.Exceptions;

/// <summary>
/// Thrown when the provider returns HTTP 429 after all Polly retries are exhausted.
/// </summary>
public sealed class RateLimitExceededException : DomainException
{
    public string ProviderId { get; }

    public RateLimitExceededException(string providerId, string? detail = null)
        : base($"[{providerId}] Rate limit exceeded.{(detail is null ? string.Empty : " " + detail)}")
    {
        ProviderId = providerId;
    }
}
