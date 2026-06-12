using SemanticChain.Management.Application.Models;

namespace SemanticChain.Management.Application.Abstractions;

public interface IHealthService
{
    Task<HealthStatusDto> GetStatusAsync(CancellationToken cancellationToken = default);
}
