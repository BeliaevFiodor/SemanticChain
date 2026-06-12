namespace SemanticChain.Data.Model;

public sealed class Project
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<ProjectPipelineLink> PipelineLinks { get; set; } = new List<ProjectPipelineLink>();
    public ICollection<AgentProjectLink> AgentLinks { get; set; } = new List<AgentProjectLink>();
}

public sealed class PipelineDefinition
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid? ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<PipelineVersion> Versions { get; set; } = new List<PipelineVersion>();
}

public sealed class PipelineVersion
{
    public Guid Id { get; set; }
    public Guid PipelineDefinitionId { get; set; }
    public int Version { get; set; }
    public string? SettingsJson { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public PipelineDefinition PipelineDefinition { get; set; } = null!;
    public ICollection<PipelineStep> Steps { get; set; } = new List<PipelineStep>();
}

public sealed class PipelineStep
{
    public Guid Id { get; set; }
    public Guid PipelineVersionId { get; set; }
    public string StageKey { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public Guid? AgentConfigVersionId { get; set; }
    public int Sequence { get; set; }

    public PipelineVersion PipelineVersion { get; set; } = null!;
    public AgentConfigVersion? AgentConfigVersion { get; set; }
    public ICollection<StepTransition> OutgoingTransitions { get; set; } = new List<StepTransition>();
}

public sealed class StepTransition
{
    public Guid Id { get; set; }
    public Guid PipelineVersionId { get; set; }
    public Guid FromStepId { get; set; }
    public Guid ToStepId { get; set; }
    public string RuleType { get; set; } = string.Empty;
    public string? RuleJson { get; set; }
    public int Priority { get; set; }

    public PipelineVersion PipelineVersion { get; set; } = null!;
    public PipelineStep FromStep { get; set; } = null!;
}

public sealed class ProjectPipelineLink
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid PipelineVersionId { get; set; }
    public bool IsDefault { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public Project Project { get; set; } = null!;
    public PipelineVersion PipelineVersion { get; set; } = null!;
}
