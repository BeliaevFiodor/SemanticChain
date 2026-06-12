using SemanticChain.Application.Models;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IPipelineRunner
{
    Task<RunSnapshot> RunAsync(PipelineExecutionRequest request, CancellationToken cancellationToken = default);
}