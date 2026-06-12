using SemanticChain.Management.Application.Abstractions;
using SemanticChain.Management.Application.Models;

namespace SemanticChain.Management.Application.Services;

public sealed class DefaultFeaturesService : IFeaturesService
{
    private static readonly IReadOnlyList<FeatureDto> Features =
    [
        new FeatureDto("profiles"),
        new FeatureDto("dna"),
        new FeatureDto("pipelines"),
        new FeatureDto("experiments")
    ];

    public Task<IReadOnlyList<FeatureDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Features);
    }
}
