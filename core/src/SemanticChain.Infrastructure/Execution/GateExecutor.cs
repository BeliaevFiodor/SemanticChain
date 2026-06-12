using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Exceptions;
using SemanticChain.Core.Abstractions;
using SemanticChain.Core.Models;

namespace SemanticChain.Infrastructure.Execution;

public sealed class GateExecutor : IGateExecutor
{
    private readonly IReadOnlyDictionary<string, IGate> _gates;

    public GateExecutor(IEnumerable<IGate> gates)
    {
        ArgumentNullException.ThrowIfNull(gates);
        _gates = gates.ToDictionary(gate => gate.Id, StringComparer.OrdinalIgnoreCase);
    }

    public Task<GateExecutionResult> EvaluateAsync(GateContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!_gates.TryGetValue(context.GateId, out var implementation))
        {
            throw new InvalidPipelineRequestException($"Gate '{context.GateId}' is not registered.");
        }

        return implementation.EvaluateAsync(context, cancellationToken);
    }
}