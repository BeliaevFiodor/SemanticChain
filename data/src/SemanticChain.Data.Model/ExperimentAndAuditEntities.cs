namespace SemanticChain.Data.Model;

public sealed class Experiment
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<ExperimentVariant> Variants { get; set; } = new List<ExperimentVariant>();
}

public sealed class ExperimentVariant
{
    public Guid Id { get; set; }
    public Guid ExperimentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid PipelineVersionId { get; set; }
    public decimal TrafficPercent { get; set; }

    public Experiment Experiment { get; set; } = null!;
}

public sealed class ExperimentRunLink
{
    public Guid Id { get; set; }
    public Guid ExperimentVariantId { get; set; }
    public Guid RunId { get; set; }

    public ExperimentVariant ExperimentVariant { get; set; } = null!;
}

public sealed class AuditLog
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid? ProjectId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityType { get; set; } = string.Empty;
    public string EntityId { get; set; } = string.Empty;
    public string? DetailsJson { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

public sealed class SecretReference
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid? ProjectId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
}
