namespace SemanticChain.Data.Model;

public sealed class PromptTemplate
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid? ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<PromptTemplateVersion> Versions { get; set; } = new List<PromptTemplateVersion>();
    public ICollection<PromptTemplateTag> PromptTags { get; set; } = new List<PromptTemplateTag>();
}

public sealed class PromptTemplateVersion
{
    public Guid Id { get; set; }
    public Guid PromptTemplateId { get; set; }
    public int Version { get; set; }
    public string Template { get; set; } = string.Empty;
    public string? MetadataJson { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public PromptTemplate PromptTemplate { get; set; } = null!;
}

public sealed class Tag
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<PromptTemplateTag> PromptTemplates { get; set; } = new List<PromptTemplateTag>();
}

public sealed class PromptTemplateTag
{
    public Guid PromptTemplateId { get; set; }
    public Guid TagId { get; set; }

    public PromptTemplate PromptTemplate { get; set; } = null!;
    public Tag Tag { get; set; } = null!;
}

public sealed class AgentDefinition
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public ICollection<AgentConfigVersion> Versions { get; set; } = new List<AgentConfigVersion>();
    public ICollection<AgentProjectLink> ProjectLinks { get; set; } = new List<AgentProjectLink>();
}

public sealed class AgentConfigVersion
{
    public Guid Id { get; set; }
    public Guid AgentDefinitionId { get; set; }
    public int Version { get; set; }
    public string ModelKey { get; set; } = string.Empty;
    public string? RuntimeOptionsJson { get; set; }
    public Guid? PromptTemplateVersionId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public AgentDefinition AgentDefinition { get; set; } = null!;
    public PromptTemplateVersion? PromptTemplateVersion { get; set; }
}

public sealed class AgentProjectLink
{
    public Guid Id { get; set; }
    public Guid AgentDefinitionId { get; set; }
    public Guid ProjectId { get; set; }
    public string UpdateMode { get; set; } = "pinned";
    public Guid? ActiveAgentConfigVersionId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }

    public AgentDefinition AgentDefinition { get; set; } = null!;
    public Project Project { get; set; } = null!;
    public AgentConfigVersion? ActiveAgentConfigVersion { get; set; }
}
