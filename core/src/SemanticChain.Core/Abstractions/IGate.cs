using SemanticChain.Core.Models;

namespace SemanticChain.Core.Abstractions;

public interface IGate
{
    string Id { get; }

    string DisplayName { get; }

    Task<GateExecutionResult> EvaluateAsync(GateContext context, CancellationToken cancellationToken = default);
}