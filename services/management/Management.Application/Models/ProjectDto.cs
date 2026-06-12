namespace SemanticChain.Management.Application.Models;

public sealed record ProjectDto(
    Guid Id,
    string UserId,
    string Name,
    DateTimeOffset CreatedAtUtc);
