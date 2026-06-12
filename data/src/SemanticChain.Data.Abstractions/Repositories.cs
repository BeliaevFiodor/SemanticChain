using SemanticChain.Data.Model;

namespace SemanticChain.Data.Abstractions;

public interface IRunRepository
{
    Task<Run?> TryGetByIdempotencyAsync(Guid projectId, string callerScope, string idempotencyKey, CancellationToken cancellationToken = default);

    Task AddAsync(Run run, CancellationToken cancellationToken = default);

    Task AddStepAsync(RunStep step, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ICatalogRepository
{
    Task<PromptTemplateVersion> AddPromptVersionAsync(PromptTemplateVersion version, CancellationToken cancellationToken = default);

    Task<AgentConfigVersion> AddAgentVersionAsync(AgentConfigVersion version, CancellationToken cancellationToken = default);

    Task<PipelineVersion> AddPipelineVersionAsync(PipelineVersion version, CancellationToken cancellationToken = default);
}

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Project>> GetByUserAsync(string userId, CancellationToken cancellationToken = default);
}
