namespace SemanticChain.Management.Application.Exceptions;

public class ManagementApplicationException : Exception
{
    public ManagementApplicationException(string message)
        : base(message)
    {
    }

    public ManagementApplicationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
