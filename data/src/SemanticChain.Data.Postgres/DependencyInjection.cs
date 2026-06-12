using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SemanticChain.Data.Abstractions;

namespace SemanticChain.Data.Postgres;

public static class DependencyInjection
{
    public static IServiceCollection AddSemanticChainDataPostgres(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContext<SemanticChainDbContext>(options =>
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseInMemoryDatabase("semantic-chain-dev");
                return;
            }

            options.UseNpgsql(connectionString);
        });

        services.AddScoped<IRunRepository, PostgresRunRepository>();
        services.AddScoped<ICatalogRepository, PostgresCatalogRepository>();
        services.AddScoped<IProjectRepository, PostgresProjectRepository>();

        return services;
    }
}
