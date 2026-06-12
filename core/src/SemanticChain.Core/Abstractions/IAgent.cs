using SemanticChain.Core.Models;

namespace SemanticChain.Core.Abstractions;

public interface IAgent
{
    string Id { get; }

    string DisplayName { get; }

    Task<AgentExecutionResult> ExecuteAsync(ContextBundle context, AgentRuntimeOptions options, CancellationToken cancellationToken = default);
}