using SemanticChain.Application.Exceptions;
using SemanticChain.Core.Abstractions;
using SemanticChain.Core.Models;

namespace SemanticChain.Infrastructure.Gates;

public sealed class TopScoreGate : IGate
{
    public TopScoreGate(string id, string? displayName = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Gate id must be provided.", nameof(id));
        }

        Id = id;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
    }

    public string Id { get; }

    public string DisplayName { get; }

    public Task<GateExecutionResult> EvaluateAsync(GateContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        cancellationToken.ThrowIfCancellationRequested();

        var selectCount = ResolveSelectCount(context.Settings, context.Candidates.Count);
        var selected = context.Candidates
            .OrderByDescending(candidate => candidate.Score)
            .ThenBy(candidate => candidate.Id, StringComparer.OrdinalIgnoreCase)
            .Take(selectCount)
            .ToArray();

        var selectedIds = selected.Select(candidate => candidate.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var decisions = context.Candidates
            .Select(candidate => new GateDecision(
                CandidateId: candidate.Id,
                Accepted: selectedIds.Contains(candidate.Id),
                Score: candidate.Score,
                Reason: selectedIds.Contains(candidate.Id) ? null : "filtered_by_score",
                Rank: selectedIds.Contains(candidate.Id)
                    ? Array.FindIndex(selected, selectedCandidate => string.Equals(selectedCandidate.Id, candidate.Id, StringComparison.OrdinalIgnoreCase)) + 1
                    : null))
            .ToArray();

        var result = new GateExecutionResult(
            GateId: Id,
            Decisions: decisions,
            SelectedCandidates: selected,
            EvaluatedAtUtc: DateTimeOffset.UtcNow,
            Metadata: context.Settings);

        return Task.FromResult(result);
    }

    private static int ResolveSelectCount(IReadOnlyDictionary<string, string>? settings, int candidateCount)
    {
        if (settings is null || !settings.TryGetValue("selectCount", out var rawValue))
        {
            return Math.Min(1, Math.Max(0, candidateCount));
        }

        if (!int.TryParse(rawValue, out var parsedValue))
        {
            throw new InvalidPipelineRequestException($"Invalid selectCount value '{rawValue}'.");
        }

        if (parsedValue < 0)
        {
            throw new InvalidPipelineRequestException("selectCount must be greater than or equal to 0.");
        }

        return Math.Min(parsedValue, candidateCount);
    }
}