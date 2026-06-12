using SemanticChain.Management.Application.Abstractions;
using SemanticChain.Management.Application.Models;

namespace SemanticChain.Management.Application.Services;

public sealed class DefaultDnaService : IDnaService
{
    public Task<DnaContextDto> GetForUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        var result = new DnaContextDto(
            Voice: "neutral",
            Tone: "balanced",
            Style: "concise",
            Genre: "general",
            Attributes: new Dictionary<string, string>
            {
                ["userId"] = userId,
                ["source"] = "in-memory"
            });

        return Task.FromResult(result);
    }
}
