namespace CleanArchitecture.Domain.Exceptions;

public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message)
        : base(message)
    {
        Code = "domain_error";
    }

    public DomainException(string code, string message)
        : base(message)
    {
        Code = code;
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
        Code = "domain_error";
    }

    public DomainException(string code, string message, params object[] args)
        : base(string.Format(message, args))
    {
        Code = code;
    }
}
