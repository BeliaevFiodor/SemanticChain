using SemanticChain.Application.Abstractions;
using SemanticChain.Application.Models;
using SemanticChain.Application.Services;
using SemanticChain.Core.Abstractions;
using SemanticChain.Core.Enums;
using SemanticChain.Core.Models;
using SemanticChain.Infrastructure.Agents;
using SemanticChain.Infrastructure.Execution;
using SemanticChain.Infrastructure.Gates;
using SemanticChain.Infrastructure.Profiles;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
	options.AddDefaultPolicy(policy =>
		policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddSingleton<IEnumerable<IAgent>>(_ => new IAgent[]
{
	new EchoAgent("agent.echo", "Echo Agent")
});

builder.Services.AddSingleton<IEnumerable<IGate>>(_ => new IGate[]
{
	new TopScoreGate("gate.top", "Top Score Gate")
});

builder.Services.AddSingleton<IProfileResolver>(_ =>
	new InMemoryProfileResolver(new[] { DemoProfile() }));

builder.Services.AddSingleton<IContextMerger, DefaultContextMerger>();
builder.Services.AddSingleton<IPipelinePlanner, DefaultPipelinePlanner>();
builder.Services.AddSingleton<IAgentExecutor, AgentExecutor>();
builder.Services.AddSingleton<IGateExecutor, GateExecutor>();
builder.Services.AddSingleton<IMetricsCollector, DefaultMetricsCollector>();
builder.Services.AddSingleton<IRunSnapshotFactory, DefaultRunSnapshotFactory>();
builder.Services.AddSingleton<IPipelineRunner, DefaultPipelineRunner>();
builder.Services.AddSingleton<IWorkflowOrchestrator, DefaultWorkflowOrchestrator>();

var app = builder.Build();

app.UseCors();

app.MapGet("/", () => Results.Ok(new
{
	service = "orchestrator-host",
	status = "ok",
	now = DateTimeOffset.UtcNow
}));

app.MapGet("/api/profiles", async (IProfileResolver resolver, CancellationToken ct) =>
{
	var profiles = await resolver.ListAsync(ct);
	return Results.Ok(profiles.Select(profile => new
	{
		profile.Id,
		profile.Name,
		profile.Description,
		pipeline = new
		{
			profile.Pipeline.Id,
			profile.Pipeline.Name,
			profile.Pipeline.Version
		}
	}));
});

app.MapPost("/api/run", async (RunRequest request, IWorkflowOrchestrator orchestrator, CancellationToken ct) =>
{
	var task = new OrchestrationTask(
		Id: request.TaskId ?? Guid.NewGuid().ToString("N"),
		Title: request.TaskTitle,
		Description: request.TaskDescription,
		Domain: request.Domain,
		Language: request.Language);

	var context = new ContextBundle(
		Task: task,
		Dna: request.Dna is null
			? null
			: new DnaContext(
				Voice: request.Dna.Voice,
				Tone: request.Dna.Tone,
				Style: request.Dna.Style,
				Genre: request.Dna.Genre,
				Constraints: request.Dna.Constraints,
				References: request.Dna.References,
				Attributes: request.Dna.Attributes),
		Variables: request.Variables,
		Notes: request.Notes);

	var runRequest = new PipelineRunRequest(
		ProfileId: request.ProfileId,
		Context: context,
		Overrides: request.Overrides,
		RuntimeOptions: request.RuntimeOptions is null
			? null
			: new AgentRuntimeOptions(
				request.RuntimeOptions.Model,
				request.RuntimeOptions.Temperature,
				request.RuntimeOptions.MaxTokens,
				request.RuntimeOptions.Overrides),
		CorrelationId: request.CorrelationId);

	var result = await orchestrator.ExecuteAsync(runRequest, ct);
	return Results.Ok(result);
});

app.Run("http://localhost:5101");

static Profile DemoProfile()
{
	var stages = new[]
	{
		new StageSpec(
			Id: "stage-1",
			Name: "Echo Generation",
			Kind: StageKind.Agent,
			AgentId: "agent.echo",
			Order: 1),
		new StageSpec(
			Id: "stage-2",
			Name: "Top Score Selection",
			Kind: StageKind.Gate,
			GateId: "gate.top",
			Order: 2,
			Settings: new Dictionary<string, string> { ["selectCount"] = "1" })
	};

	var pipeline = new PipelineSpec(
		Id: "pipeline.default",
		Name: "Default Pipeline",
		Version: "1.0.0",
		ProfileId: "profile.default",
		Stages: stages,
		Settings: new Dictionary<string, string> { ["mode"] = "default" });

	return new Profile(
		Id: "profile.default",
		Name: "Default Profile",
		Description: "Simple local demo profile",
		DnaRequirement: DnaRequirement.Optional,
		Pipeline: pipeline,
		Agents: new[] { new AgentSpec("agent.echo", "Echo Agent", "demo-model", 0.7) },
		Defaults: new Dictionary<string, string> { ["audience"] = "general" });
}

public sealed record RunRequest(
	string ProfileId,
	string TaskTitle,
	string? TaskId = null,
	string? TaskDescription = null,
	string? Domain = null,
	string? Language = null,
	string? CorrelationId = null,
	RunDna? Dna = null,
	RunRuntimeOptions? RuntimeOptions = null,
	IReadOnlyDictionary<string, string>? Variables = null,
	IReadOnlyDictionary<string, string>? Overrides = null,
	IReadOnlyList<string>? Notes = null);

public sealed record RunDna(
	string? Voice = null,
	string? Tone = null,
	string? Style = null,
	string? Genre = null,
	IReadOnlyList<string>? Constraints = null,
	IReadOnlyList<string>? References = null,
	IReadOnlyDictionary<string, string>? Attributes = null);

public sealed record RunRuntimeOptions(
	string? Model = null,
	double? Temperature = null,
	int? MaxTokens = null,
	IReadOnlyDictionary<string, string>? Overrides = null);
