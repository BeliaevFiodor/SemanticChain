using SemanticChain.Management.Application.Models;

namespace SemanticChain.Management.Application.Abstractions;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetByUserAsync(string userId, CancellationToken cancellationToken = default);
}
