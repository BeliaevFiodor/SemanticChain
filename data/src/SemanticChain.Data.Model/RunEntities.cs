namespace SemanticChain.Data.Model;

public sealed class Run
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid ProjectId { get; set; }
    public Guid PipelineVersionId { get; set; }
    public string? CallerScope { get; set; }
    public string? IdempotencyKey { get; set; }
    public string ConfigHash { get; set; } = string.Empty;
    public string? CorrelationId { get; set; }
    public string InputContextJson { get; set; } = string.Empty;
    public DateTimeOffset StartedAtUtc { get; set; }
    public DateTimeOffset CompletedAtUtc { get; set; }

    public ICollection<RunStep> Steps { get; set; } = new List<RunStep>();
    public ICollection<RunMetric> Metrics { get; set; } = new List<RunMetric>();
}

public sealed class RunStep
{
    public Guid Id { get; set; }
    public Guid RunId { get; set; }
    public Guid PipelineStepId { get; set; }
    public string Kind { get; set; } = string.Empty;
    public int Sequence { get; set; }
    public string? Status { get; set; }
    public DateTimeOffset StartedAtUtc { get; set; }
    public DateTimeOffset CompletedAtUtc { get; set; }

    public Run Run { get; set; } = null!;
    public ICollection<RunCandidate> Candidates { get; set; } = new List<RunCandidate>();
    public ICollection<RunGateDecision> GateDecisions { get; set; } = new List<RunGateDecision>();
}

public sealed class RunCandidate
{
    public Guid Id { get; set; }
    public Guid RunStepId { get; set; }
    public string Content { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public int Rank { get; set; }

    public RunStep RunStep { get; set; } = null!;
}

public sealed class RunGateDecision
{
    public Guid Id { get; set; }
    public Guid RunStepId { get; set; }
    public bool Accepted { get; set; }
    public string? Reason { get; set; }
    public int? SelectedRank { get; set; }

    public RunStep RunStep { get; set; } = null!;
}

public sealed class RunMetric
{
    public Guid Id { get; set; }
    public Guid RunId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }

    public Run Run { get; set; } = null!;
}

public sealed class RunArtifact
{
    public Guid Id { get; set; }
    public Guid RunId { get; set; }
    public string ArtifactType { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? MetadataJson { get; set; }
}
