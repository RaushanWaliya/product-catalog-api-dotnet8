namespace ProductCatalog.Domain.Exceptions;

public sealed class UnauthorizedDomainException : Exception
{
    public UnauthorizedDomainException(string message) : base(message)
    {
    }
}
