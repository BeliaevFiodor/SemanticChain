using SemanticChain.Data.Abstractions;
using SemanticChain.Management.Application.Abstractions;
using SemanticChain.Management.Application.Models;

namespace SemanticChain.Management.Application.Services;

public sealed class DefaultProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public DefaultProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository ?? throw new ArgumentNullException(nameof(projectRepository));
    }

    public async Task<IReadOnlyList<ProjectDto>> GetByUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var projects = await _projectRepository.GetByUserAsync(userId, cancellationToken).ConfigureAwait(false);

        return projects
            .Select(project => new ProjectDto(project.Id, project.UserId, project.Name, project.CreatedAtUtc))
            .ToList();
    }
}
