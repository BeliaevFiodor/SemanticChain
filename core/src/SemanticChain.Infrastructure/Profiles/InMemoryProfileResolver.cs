using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Exceptions;
using SemanticChain.Core.Models;

namespace SemanticChain.Infrastructure.Profiles;

public sealed class InMemoryProfileResolver : IProfileResolver
{
    private readonly IReadOnlyDictionary<string, Profile> _profiles;

    public InMemoryProfileResolver(IEnumerable<Profile> profiles)
    {
        ArgumentNullException.ThrowIfNull(profiles);

        _profiles = profiles.ToDictionary(profile => profile.Id, StringComparer.OrdinalIgnoreCase);
    }

    public Task<Profile> ResolveAsync(string profileId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (string.IsNullOrWhiteSpace(profileId))
        {
            throw new InvalidPipelineRequestException("Profile id must be provided.");
        }

        if (!_profiles.TryGetValue(profileId, out var profile))
        {
            throw new ProfileNotFoundException(profileId);
        }

        return Task.FromResult(profile);
    }

    public Task<IReadOnlyList<Profile>> ListAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<Profile> profiles = _profiles.Values
            .OrderBy(profile => profile.Id, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return Task.FromResult(profiles);
    }
}