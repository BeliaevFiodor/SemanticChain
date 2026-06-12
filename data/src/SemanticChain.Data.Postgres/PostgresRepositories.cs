using Microsoft.EntityFrameworkCore;
using SemanticChain.Data.Abstractions;
using SemanticChain.Data.Model;

namespace SemanticChain.Data.Postgres;

public sealed class PostgresRunRepository : IRunRepository
{
    private readonly SemanticChainDbContext _dbContext;

    public PostgresRunRepository(SemanticChainDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Run?> TryGetByIdempotencyAsync(Guid projectId, string callerScope, string idempotencyKey, CancellationToken cancellationToken = default)
    {
        return _dbContext.Runs
            .FirstOrDefaultAsync(
                x => x.ProjectId == projectId
                    && x.CallerScope == callerScope
                    && x.IdempotencyKey == idempotencyKey,
                cancellationToken);
    }

    public Task AddAsync(Run run, CancellationToken cancellationToken = default)
    {
        return _dbContext.Runs.AddAsync(run, cancellationToken).AsTask();
    }

    public Task AddStepAsync(RunStep step, CancellationToken cancellationToken = default)
    {
        return _dbContext.RunSteps.AddAsync(step, cancellationToken).AsTask();
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}

public sealed class PostgresCatalogRepository : ICatalogRepository
{
    private readonly SemanticChainDbContext _dbContext;

    public PostgresCatalogRepository(SemanticChainDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PromptTemplateVersion> AddPromptVersionAsync(PromptTemplateVersion version, CancellationToken cancellationToken = default)
    {
        var result = await _dbContext.PromptTemplateVersions.AddAsync(version, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result.Entity;
    }

    public async Task<AgentConfigVersion> AddAgentVersionAsync(AgentConfigVersion version, CancellationToken cancellationToken = default)
    {
        var result = await _dbContext.AgentConfigVersions.AddAsync(version, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result.Entity;
    }

    public async Task<PipelineVersion> AddPipelineVersionAsync(PipelineVersion version, CancellationToken cancellationToken = default)
    {
        var result = await _dbContext.PipelineVersions.AddAsync(version, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return result.Entity;
    }
}

public sealed class PostgresProjectRepository : IProjectRepository
{
    private readonly SemanticChainDbContext _dbContext;

    public PostgresProjectRepository(SemanticChainDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Project?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return _dbContext.Projects.FirstOrDefaultAsync(x => x.Id == projectId, cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> GetByUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        var projects = await _dbContext.Projects
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return projects;
    }
}
