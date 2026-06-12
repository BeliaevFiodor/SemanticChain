using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Exceptions;
using SemanticChain.Application.Models;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SemanticChain.Application.Services;

public sealed class DefaultPipelineRunner : IPipelineRunner
{
    private readonly IAgentExecutor _agentExecutor;
    private readonly IGateExecutor _gateExecutor;
    private readonly IRunSnapshotFactory _runSnapshotFactory;

    public DefaultPipelineRunner(
        IAgentExecutor agentExecutor,
        IGateExecutor gateExecutor,
        IRunSnapshotFactory runSnapshotFactory)
    {
        _agentExecutor = agentExecutor ?? throw new ArgumentNullException(nameof(agentExecutor));
        _gateExecutor = gateExecutor ?? throw new ArgumentNullException(nameof(gateExecutor));
        _runSnapshotFactory = runSnapshotFactory ?? throw new ArgumentNullException(nameof(runSnapshotFactory));
    }

    public async Task<RunSnapshot> RunAsync(PipelineExecutionRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var startedAtUtc = DateTimeOffset.UtcNow;
        var agentRuns = new List<AgentExecutionResult>();
        var gateRuns = new List<GateExecutionResult>();
        var currentCandidates = new List<Candidate>();

        foreach (var stage in request.Resolution.OrderedStages)
        {
            cancellationToken.ThrowIfCancellationRequested();

            switch (stage.Kind)
            {
                case StageKind.Agent:
                {
                    var agent = ResolveAgent(request.Profile, stage);
                    var execution = await _agentExecutor.ExecuteAsync(
                        agent,
                        request.Context,
                        ResolveRuntimeOptions(agent, request.RuntimeOptions),
                        cancellationToken).ConfigureAwait(false);

                    var normalized = NormalizeAgentExecution(execution, stage, agent);
                    agentRuns.Add(normalized);
                    currentCandidates.AddRange(normalized.Candidates);
                    break;
                }

                case StageKind.Gate:
                {
                    var gateResult = await _gateExecutor.EvaluateAsync(
                        new GateContext(stage.GateId!, stage.Id, currentCandidates, stage.Settings),
                        cancellationToken).ConfigureAwait(false);

                    gateRuns.Add(gateResult);
                    currentCandidates = gateResult.SelectedCandidates.ToList();
                    break;
                }

                case StageKind.Evaluation:
                case StageKind.Custom:
                    throw new InvalidPipelineRequestException($"Stage kind '{stage.Kind}' is not supported yet.");

                default:
                    throw new InvalidPipelineRequestException($"Unknown stage kind '{stage.Kind}'.");
            }
        }

        var completedAtUtc = DateTimeOffset.UtcNow;
        var runId = Guid.NewGuid().ToString("N");

        var state = new PipelineExecutionState(
            runId,
            request.Profile,
            request.Context,
            agentRuns,
            gateRuns,
            currentCandidates,
            startedAtUtc,
            completedAtUtc,
            request.CorrelationId is null ? null : new Dictionary<string, string> { ["correlationId"] = request.CorrelationId });

        return _runSnapshotFactory.Create(state, BuildConfigHash(request), state.Metadata);
    }

    private static AgentSpec ResolveAgent(Profile profile, StageSpec stage)
    {
        var agent = profile.Agents.FirstOrDefault(candidate => string.Equals(candidate.Id, stage.AgentId, StringComparison.OrdinalIgnoreCase));
        if (agent is null)
        {
            throw new InvalidPipelineRequestException($"Agent '{stage.AgentId}' was not found in profile '{profile.Id}'.");
        }

        return agent;
    }

    private static AgentRuntimeOptions ResolveRuntimeOptions(AgentSpec agent, AgentRuntimeOptions? options)
    {
        if (options is null)
        {
            return new AgentRuntimeOptions(agent.Model, agent.Temperature, agent.MaxTokens, agent.Settings);
        }

        return options with
        {
            Model = options.Model ?? agent.Model,
            Temperature = options.Temperature ?? agent.Temperature,
            MaxTokens = options.MaxTokens ?? agent.MaxTokens,
            Overrides = options.Overrides ?? agent.Settings
        };
    }

    private static AgentExecutionResult NormalizeAgentExecution(AgentExecutionResult execution, StageSpec stage, AgentSpec agent)
    {
        var candidates = execution.Candidates
            .Select(candidate => candidate with
            {
                AgentId = string.IsNullOrWhiteSpace(candidate.AgentId) ? agent.Id : candidate.AgentId,
                StageId = string.IsNullOrWhiteSpace(candidate.StageId) ? stage.Id : candidate.StageId,
                GeneratedAtUtc = candidate.GeneratedAtUtc == default ? execution.ExecutedAtUtc : candidate.GeneratedAtUtc
            })
            .ToArray();

        return execution with { Candidates = candidates, AgentId = agent.Id };
    }

    private static string BuildConfigHash(PipelineExecutionRequest request)
    {
        var payload = new
        {
            ProfileId = request.Profile.Id,
            PipelineId = request.Profile.Pipeline.Id,
            PipelineVersion = request.Profile.Pipeline.Version,
            PipelineSettings = NormalizeDictionary(request.Profile.Pipeline.Settings),
            DnaRequirement = request.Profile.DnaRequirement,
            ProfileDefaults = NormalizeDictionary(request.Profile.Defaults),
            Agents = request.Profile.Agents
                .OrderBy(agent => agent.Id, StringComparer.OrdinalIgnoreCase)
                .Select(agent => new
                {
                    agent.Id,
                    agent.Name,
                    agent.Model,
                    agent.Temperature,
                    agent.MaxTokens,
                    agent.Weight,
                    agent.PromptVersion,
                    Settings = NormalizeDictionary(agent.Settings)
                })
                .ToArray(),
            Stages = request.Resolution.OrderedStages
                .OrderBy(stage => stage.Order)
                .ThenBy(stage => stage.Id, StringComparer.OrdinalIgnoreCase)
                .Select(stage => new
                {
                    stage.Id,
                    stage.Name,
                    stage.Kind,
                    stage.AgentId,
                    stage.GateId,
                    stage.Enabled,
                    stage.Order,
                    Settings = NormalizeDictionary(stage.Settings)
                })
                .ToArray(),
            RuntimeOptions = request.RuntimeOptions is null
                ? null
                : new
                {
                    request.RuntimeOptions.Model,
                    request.RuntimeOptions.Temperature,
                    request.RuntimeOptions.MaxTokens,
                    Overrides = NormalizeDictionary(request.RuntimeOptions.Overrides)
                },
            Context = new
            {
                request.Context.Task.Id,
                request.Context.Task.Title,
                request.Context.Task.Description,
                request.Context.Task.Domain,
                request.Context.Task.Language,
                TaskMetadata = NormalizeDictionary(request.Context.Task.Metadata),
                Dna = request.Context.Dna is null
                    ? null
                    : new
                    {
                        request.Context.Dna.Voice,
                        request.Context.Dna.Tone,
                        request.Context.Dna.Style,
                        request.Context.Dna.Genre,
                        Constraints = request.Context.Dna.Constraints?.OrderBy(item => item, StringComparer.Ordinal).ToArray(),
                        References = request.Context.Dna.References?.OrderBy(item => item, StringComparer.Ordinal).ToArray(),
                        Attributes = NormalizeDictionary(request.Context.Dna.Attributes)
                    },
                Variables = NormalizeDictionary(request.Context.Variables),
                Notes = request.Context.Notes?.OrderBy(item => item, StringComparer.Ordinal).ToArray()
            }
        };

        var json = JsonSerializer.Serialize(payload);
        var bytes = Encoding.UTF8.GetBytes(json);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static IReadOnlyList<KeyValuePair<string, string>> NormalizeDictionary(IReadOnlyDictionary<string, string>? dictionary)
        => dictionary is null
            ? Array.Empty<KeyValuePair<string, string>>()
            : dictionary
                .OrderBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
                .Select(item => new KeyValuePair<string, string>(item.Key, item.Value))
                .ToArray();
}