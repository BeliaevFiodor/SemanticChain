using SemanticChain.Management.Application.Abstractions;
using SemanticChain.Management.Application.Models;

namespace SemanticChain.Management.Application.Services;

public sealed class DefaultHealthService : IHealthService
{
    public Task<HealthStatusDto> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new HealthStatusDto("healthy", DateTimeOffset.UtcNow));
    }
}
