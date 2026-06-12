using Microsoft.EntityFrameworkCore;
using SemanticChain.Data.Model;

namespace SemanticChain.Data.Postgres;

public sealed class SemanticChainDbContext : DbContext
{
    public SemanticChainDbContext(DbContextOptions<SemanticChainDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<PromptTemplate> PromptTemplates => Set<PromptTemplate>();
    public DbSet<PromptTemplateVersion> PromptTemplateVersions => Set<PromptTemplateVersion>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<PromptTemplateTag> PromptTemplateTags => Set<PromptTemplateTag>();
    public DbSet<AgentDefinition> AgentDefinitions => Set<AgentDefinition>();
    public DbSet<AgentConfigVersion> AgentConfigVersions => Set<AgentConfigVersion>();
    public DbSet<AgentProjectLink> AgentProjectLinks => Set<AgentProjectLink>();
    public DbSet<PipelineDefinition> PipelineDefinitions => Set<PipelineDefinition>();
    public DbSet<PipelineVersion> PipelineVersions => Set<PipelineVersion>();
    public DbSet<PipelineStep> PipelineSteps => Set<PipelineStep>();
    public DbSet<StepTransition> StepTransitions => Set<StepTransition>();
    public DbSet<ProjectPipelineLink> ProjectPipelineLinks => Set<ProjectPipelineLink>();
    public DbSet<Run> Runs => Set<Run>();
    public DbSet<RunStep> RunSteps => Set<RunStep>();
    public DbSet<RunCandidate> RunCandidates => Set<RunCandidate>();
    public DbSet<RunGateDecision> RunGateDecisions => Set<RunGateDecision>();
    public DbSet<RunMetric> RunMetrics => Set<RunMetric>();
    public DbSet<RunArtifact> RunArtifacts => Set<RunArtifact>();
    public DbSet<Experiment> Experiments => Set<Experiment>();
    public DbSet<ExperimentVariant> ExperimentVariants => Set<ExperimentVariant>();
    public DbSet<ExperimentRunLink> ExperimentRunLinks => Set<ExperimentRunLink>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SecretReference> SecretReferences => Set<SecretReference>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("project");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserId, x.Name, x.IsDeleted }).IsUnique();
        });

        modelBuilder.Entity<PromptTemplate>(entity =>
        {
            entity.ToTable("prompt_template");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserId, x.ProjectId, x.Name, x.IsDeleted }).IsUnique();
        });

        modelBuilder.Entity<PromptTemplateVersion>(entity =>
        {
            entity.ToTable("prompt_template_version");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PromptTemplateId, x.Version }).IsUnique();
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.ToTable("tag");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<PromptTemplateTag>(entity =>
        {
            entity.ToTable("prompt_template_tag");
            entity.HasKey(x => new { x.PromptTemplateId, x.TagId });
        });

        modelBuilder.Entity<AgentDefinition>(entity =>
        {
            entity.ToTable("agent_definition");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserId, x.Name, x.IsDeleted }).IsUnique();
        });

        modelBuilder.Entity<AgentConfigVersion>(entity =>
        {
            entity.ToTable("agent_config_version");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.AgentDefinitionId, x.Version }).IsUnique();
        });

        modelBuilder.Entity<AgentProjectLink>(entity =>
        {
            entity.ToTable("agent_project_link");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.AgentDefinitionId, x.ProjectId }).IsUnique();
            entity.HasOne(x => x.AgentDefinition)
                .WithMany(x => x.ProjectLinks)
                .HasForeignKey(x => x.AgentDefinitionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Project)
                .WithMany(x => x.AgentLinks)
                .HasForeignKey(x => x.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.ActiveAgentConfigVersion)
                .WithMany()
                .HasForeignKey(x => x.ActiveAgentConfigVersionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PipelineDefinition>(entity =>
        {
            entity.ToTable("pipeline_definition");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserId, x.ProjectId, x.Name, x.IsDeleted }).IsUnique();
        });

        modelBuilder.Entity<PipelineVersion>(entity =>
        {
            entity.ToTable("pipeline_version");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PipelineDefinitionId, x.Version }).IsUnique();
        });

        modelBuilder.Entity<PipelineStep>(entity =>
        {
            entity.ToTable("pipeline_step");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PipelineVersionId, x.Sequence }).IsUnique();
            entity.HasOne(x => x.AgentConfigVersion)
                .WithMany()
                .HasForeignKey(x => x.AgentConfigVersionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StepTransition>(entity =>
        {
            entity.ToTable("step_transition");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.PipelineVersionId, x.FromStepId, x.Priority });
            entity.HasOne(x => x.FromStep)
                .WithMany(x => x.OutgoingTransitions)
                .HasForeignKey(x => x.FromStepId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<PipelineStep>()
                .WithMany()
                .HasForeignKey(x => x.ToStepId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProjectPipelineLink>(entity =>
        {
            entity.ToTable("project_pipeline_link");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ProjectId, x.PipelineVersionId }).IsUnique();
        });

        modelBuilder.Entity<Run>(entity =>
        {
            entity.ToTable("run");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.ConfigHash);
            entity.HasIndex(x => x.StartedAtUtc);
            entity.HasIndex(x => new { x.ProjectId, x.CallerScope, x.IdempotencyKey })
                .IsUnique()
                .HasFilter("\"IdempotencyKey\" IS NOT NULL");
        });

        modelBuilder.Entity<RunStep>(entity =>
        {
            entity.ToTable("run_step");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.RunId, x.Sequence }).IsUnique();
        });

        modelBuilder.Entity<RunCandidate>(entity =>
        {
            entity.ToTable("run_candidate");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.RunStepId, x.Rank }).IsUnique();
        });

        modelBuilder.Entity<RunGateDecision>(entity =>
        {
            entity.ToTable("run_gate_decision");
            entity.HasKey(x => x.Id);
        });

        modelBuilder.Entity<RunMetric>(entity =>
        {
            entity.ToTable("run_metric");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.RunId, x.Name }).IsUnique();
        });

        modelBuilder.Entity<RunArtifact>(entity =>
        {
            entity.ToTable("run_artifact");
            entity.HasKey(x => x.Id);
        });

        modelBuilder.Entity<Experiment>(entity =>
        {
            entity.ToTable("experiment");
            entity.HasKey(x => x.Id);
        });

        modelBuilder.Entity<ExperimentVariant>(entity =>
        {
            entity.ToTable("experiment_variant");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ExperimentId, x.Name }).IsUnique();
        });

        modelBuilder.Entity<ExperimentRunLink>(entity =>
        {
            entity.ToTable("experiment_run_link");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.ExperimentVariantId, x.RunId }).IsUnique();
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("audit_log");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserId, x.CreatedAtUtc });
        });

        modelBuilder.Entity<SecretReference>(entity =>
        {
            entity.ToTable("secret_reference");
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.UserId, x.ProjectId, x.Key }).IsUnique();
        });
    }
}
