namespace SemanticChain.Application.Exceptions;

public sealed class InvalidPipelineRequestException : ApplicationException
{
    public InvalidPipelineRequestException(string message)
        : base(message)
    {
    }
}