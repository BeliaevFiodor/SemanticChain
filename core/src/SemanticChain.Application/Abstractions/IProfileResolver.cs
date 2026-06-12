using SemanticChain.Core.Models;

namespace SemanticChain.Application.Abstractions;

public interface IProfileResolver
{
    Task<Profile> ResolveAsync(string profileId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Profile>> ListAsync(CancellationToken cancellationToken = default);
}