using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Models;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Services;

public sealed class DefaultRunSnapshotFactory : IRunSnapshotFactory
{
    private readonly IMetricsCollector _metricsCollector;

    public DefaultRunSnapshotFactory(IMetricsCollector metricsCollector)
    {
        _metricsCollector = metricsCollector ?? throw new ArgumentNullException(nameof(metricsCollector));
    }

    public RunSnapshot Create(PipelineExecutionState state, string configHash, IReadOnlyDictionary<string, string>? metadata = null)
    {
        ArgumentNullException.ThrowIfNull(state);

        return new RunSnapshot(
            state.RunId,
            state.Profile.Pipeline.Id,
            state.Profile.Id,
            state.Context,
            state.AgentRuns,
            state.GateRuns,
            _metricsCollector.Collect(state),
            configHash,
            state.StartedAtUtc,
            state.CompletedAtUtc,
            metadata);
    }
}