using SemanticChain.Management.Application.Models;

namespace SemanticChain.Management.Application.Abstractions;

public interface IFeaturesService
{
    Task<IReadOnlyList<FeatureDto>> ListAsync(CancellationToken cancellationToken = default);
}
