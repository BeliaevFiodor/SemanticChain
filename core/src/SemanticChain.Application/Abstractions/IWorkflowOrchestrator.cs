using SemanticChain.Application.Models;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IWorkflowOrchestrator
{
    Task<PipelineRunResult> ExecuteAsync(PipelineRunRequest request, CancellationToken cancellationToken = default);
}