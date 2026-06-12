using SemanticChain.Management.Application;
using SemanticChain.Management.Application.Abstractions;
using SemanticChain.Data.Postgres;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
	options.AddDefaultPolicy(policy =>
		policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddSemanticChainDataPostgres(
	builder.Configuration.GetConnectionString("Postgres"));

builder.Services.AddManagementApplication();

var app = builder.Build();

app.UseCors();

app.MapGet("/", () => Results.Ok(new
{
	service = "management-api",
	status = "ok",
	now = DateTimeOffset.UtcNow
}));

app.MapGet("/api/health", async (IHealthService healthService, CancellationToken ct) =>
{
	var status = await healthService.GetStatusAsync(ct);
	return Results.Ok(status);
});

app.MapGet("/api/dna/{userId}", async (string userId, IDnaService dnaService, CancellationToken ct) =>
{
	var dna = await dnaService.GetForUserAsync(userId, ct);
	return Results.Ok(dna);
});

app.MapGet("/api/features", async (IFeaturesService featuresService, CancellationToken ct) =>
{
	var features = await featuresService.ListAsync(ct);
	return Results.Ok(features.Select(feature => feature.Name));
});

app.MapGet("/api/projects/{userId}", async (string userId, IProjectService projectService, CancellationToken ct) =>
{
	var projects = await projectService.GetByUserAsync(userId, ct);
	return Results.Ok(projects);
});

app.Run("http://localhost:5102");
