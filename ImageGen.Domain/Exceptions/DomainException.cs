namespace ImageGen.Domain.Exceptions;

/// <summary>Base class for all domain-level errors in ImageGen.</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
    public DomainException(string message, Exception inner) : base(message, inner) { }
}
