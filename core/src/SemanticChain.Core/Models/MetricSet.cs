namespace SemanticChain.Core.Models;

public sealed record MetricSet(
    int CandidateCount,
    int SelectedCount,
    double PassRate,
    double AverageScore,
    double DiversityScore,
    TimeSpan TotalLatency,
    decimal EstimatedCost,
    IReadOnlyDictionary<string, double>? NumericValues = null,
    IReadOnlyDictionary<string, string>? Tags = null);