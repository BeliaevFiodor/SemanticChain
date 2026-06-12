namespace SemanticChain.Management.Application.Models;

public sealed record HealthStatusDto(string Status, DateTimeOffset CheckedAtUtc);
