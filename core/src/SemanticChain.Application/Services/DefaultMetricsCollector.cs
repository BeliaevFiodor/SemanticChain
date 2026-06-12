using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Models;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Services;

public sealed class DefaultMetricsCollector : IMetricsCollector
{
    public MetricSet Collect(PipelineExecutionState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        var candidateCount = state.AgentRuns.Sum(run => run.Candidates.Count);
        var selectedCount = state.SelectedCandidates.Count;
        var passRate = candidateCount == 0 ? 0 : (double)selectedCount / candidateCount;
        var averageScore = state.SelectedCandidates.Count == 0 ? 0 : state.SelectedCandidates.Average(candidate => candidate.Score);
        var diversityScore = CalculateDiversity(state.SelectedCandidates);
        var totalLatency = state.AgentRuns.Aggregate(TimeSpan.Zero, (acc, run) => acc + run.Duration);

        return new MetricSet(
            candidateCount,
            selectedCount,
            passRate,
            averageScore,
            diversityScore,
            totalLatency,
            EstimatedCost: 0m,
            Tags: state.Metadata);
    }

    private static double CalculateDiversity(IReadOnlyList<Candidate> candidates)
    {
        if (candidates.Count <= 1)
        {
            return 1.0;
        }

        var distinctContents = candidates.Select(candidate => candidate.Content).Distinct(StringComparer.Ordinal).Count();
        return (double)distinctContents / candidates.Count;
    }
}