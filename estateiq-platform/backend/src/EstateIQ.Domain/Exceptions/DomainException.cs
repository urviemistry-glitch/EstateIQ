namespace EstateIQ.Domain.Exceptions;

/// <summary>
/// Represents a violation of a domain invariant. Mapped to a client error by the API's
/// global exception handler without leaking internal implementation details.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
