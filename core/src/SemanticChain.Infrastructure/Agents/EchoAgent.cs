using SemanticChain.Core.Abstractions;
using SemanticChain.Core.Models;

namespace SemanticChain.Infrastructure.Agents;

public sealed class EchoAgent : IAgent
{
    public EchoAgent(string id, string? displayName = null)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Agent id must be provided.", nameof(id));
        }

        Id = id;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
    }

    public string Id { get; }

    public string DisplayName { get; }

    public Task<AgentExecutionResult> ExecuteAsync(ContextBundle context, AgentRuntimeOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(options);
        cancellationToken.ThrowIfCancellationRequested();

        var now = DateTimeOffset.UtcNow;
        var score = options.Temperature.HasValue
            ? Math.Clamp(1.0 - Math.Abs(options.Temperature.Value - 0.7), 0.0, 1.0)
            : 0.5;

        var text = BuildText(context, options);
        var candidate = new Candidate(
            Id: $"{Id}-{Guid.NewGuid():N}",
            StageId: string.Empty,
            AgentId: Id,
            Content: text,
            Score: score,
            Rank: 1,
            GeneratedAtUtc: now,
            Metadata: new Dictionary<string, string>
            {
                ["model"] = options.Model ?? "default",
                ["temperature"] = options.Temperature?.ToString("0.###") ?? "n/a"
            });

        var result = new AgentExecutionResult(
            AgentId: Id,
            Candidates: new[] { candidate },
            Duration: TimeSpan.Zero,
            ExecutedAtUtc: now);

        return Task.FromResult(result);
    }

    private static string BuildText(ContextBundle context, AgentRuntimeOptions options)
    {
        var task = context.Task;
        var dna = context.Dna;
        var description = string.IsNullOrWhiteSpace(task.Description) ? task.Title : $"{task.Title}: {task.Description}";
        var tone = string.IsNullOrWhiteSpace(dna?.Tone) ? "neutral" : dna.Tone;
        var style = string.IsNullOrWhiteSpace(dna?.Style) ? "default" : dna.Style;
        var model = options.Model ?? "default";

        return $"[{model}] {description} | tone={tone} | style={style}";
    }
}