namespace SemanticChain.Core.Models;

public sealed record RunSnapshot(
    string Id,
    string PipelineId,
    string ProfileId,
    ContextBundle Context,
    IReadOnlyList<AgentExecutionResult> AgentRuns,
    IReadOnlyList<GateExecutionResult> GateRuns,
    MetricSet Metrics,
    string ConfigHash,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset CompletedAtUtc,
    IReadOnlyDictionary<string, string>? Metadata = null);