using SemanticChain.Management.Application.Models;

namespace SemanticChain.Management.Application.Abstractions;

public interface IDnaService
{
    Task<DnaContextDto> GetForUserAsync(string userId, CancellationToken cancellationToken = default);
}
