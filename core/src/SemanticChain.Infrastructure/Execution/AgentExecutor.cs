using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Exceptions;
using SemanticChain.Core.Abstractions;
using SemanticChain.Core.Models;

namespace SemanticChain.Infrastructure.Execution;

public sealed class AgentExecutor : IAgentExecutor
{
    private readonly IReadOnlyDictionary<string, IAgent> _agents;

    public AgentExecutor(IEnumerable<IAgent> agents)
    {
        ArgumentNullException.ThrowIfNull(agents);
        _agents = agents.ToDictionary(agent => agent.Id, StringComparer.OrdinalIgnoreCase);
    }

    public async Task<AgentExecutionResult> ExecuteAsync(
        AgentSpec agent,
        ContextBundle context,
        AgentRuntimeOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(agent);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(options);

        if (!_agents.TryGetValue(agent.Id, out var implementation))
        {
            throw new InvalidPipelineRequestException($"Agent '{agent.Id}' is not registered.");
        }

        var result = await implementation.ExecuteAsync(context, options, cancellationToken).ConfigureAwait(false);
        return string.Equals(result.AgentId, agent.Id, StringComparison.OrdinalIgnoreCase)
            ? result
            : result with { AgentId = agent.Id };
    }
}