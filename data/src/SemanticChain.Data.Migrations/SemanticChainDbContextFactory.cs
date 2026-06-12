using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SemanticChain.Data.Postgres;

namespace SemanticChain.Data.Migrations;

public sealed class SemanticChainDbContextFactory : IDesignTimeDbContextFactory<SemanticChainDbContext>
{
    public SemanticChainDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SemanticChainDbContext>();
        var connectionString = Environment.GetEnvironmentVariable("CONNECTIONSTRINGS__POSTGRES")
            ?? "Host=localhost;Port=5432;Database=semantic_chain;Username=postgres;Password=postgres";

        optionsBuilder.UseNpgsql(connectionString);
        return new SemanticChainDbContext(optionsBuilder.Options);
    }
}
