using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Exceptions;
using SemanticChain.Application.Models;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;

namespace SemanticChain.Application.Services;

public sealed class DefaultWorkflowOrchestrator : IWorkflowOrchestrator
{
    private readonly IProfileResolver _profileResolver;
    private readonly IContextMerger _contextMerger;
    private readonly IPipelinePlanner _pipelinePlanner;
    private readonly IPipelineRunner _pipelineRunner;

    public DefaultWorkflowOrchestrator(
        IProfileResolver profileResolver,
        IContextMerger contextMerger,
        IPipelinePlanner pipelinePlanner,
        IPipelineRunner pipelineRunner)
    {
        _profileResolver = profileResolver ?? throw new ArgumentNullException(nameof(profileResolver));
        _contextMerger = contextMerger ?? throw new ArgumentNullException(nameof(contextMerger));
        _pipelinePlanner = pipelinePlanner ?? throw new ArgumentNullException(nameof(pipelinePlanner));
        _pipelineRunner = pipelineRunner ?? throw new ArgumentNullException(nameof(pipelineRunner));
    }

    public async Task<PipelineRunResult> ExecuteAsync(PipelineRunRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var profile = await _profileResolver.ResolveAsync(request.ProfileId, cancellationToken).ConfigureAwait(false);
        ValidateDnaRequirement(profile, request.Context);

        var mergedContext = _contextMerger.Merge(profile, request.Context, request.Overrides);
        var resolution = _pipelinePlanner.Resolve(profile);

        var snapshot = await _pipelineRunner.RunAsync(
            new PipelineExecutionRequest(profile, mergedContext, resolution, request.RuntimeOptions, request.CorrelationId),
            cancellationToken).ConfigureAwait(false);

        return new PipelineRunResult(
            profile,
            snapshot,
            ResolveSelectedCandidates(snapshot),
            snapshot.Metrics);
    }

    private static IReadOnlyList<Candidate> ResolveSelectedCandidates(RunSnapshot snapshot)
    {
        var fromGate = snapshot.GateRuns.LastOrDefault()?.SelectedCandidates;
        if (fromGate is { Count: > 0 })
        {
            return fromGate;
        }

        return snapshot.AgentRuns.LastOrDefault()?.Candidates ?? Array.Empty<Candidate>();
    }

    private static void ValidateDnaRequirement(Profile profile, ContextBundle context)
    {
        if (profile.DnaRequirement == DnaRequirement.Required && context.Dna is null)
        {
            throw new InvalidPipelineRequestException($"Profile '{profile.Id}' requires DNA context.");
        }
    }
}