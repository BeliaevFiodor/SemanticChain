using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IAgentExecutor
{
    Task<AgentExecutionResult> ExecuteAsync(
        AgentSpec agent,
        ContextBundle context,
        AgentRuntimeOptions options,
        CancellationToken cancellationToken = default);
}