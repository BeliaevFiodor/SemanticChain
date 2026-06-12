using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IGateExecutor
{
    Task<GateExecutionResult> EvaluateAsync(GateContext context, CancellationToken cancellationToken = default);
}