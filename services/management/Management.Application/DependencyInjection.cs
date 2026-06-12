using Microsoft.Extensions.DependencyInjection;
using SemanticChain.Management.Application.Abstractions;
using SemanticChain.Management.Application.Services;

namespace SemanticChain.Management.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddManagementApplication(this IServiceCollection services)
    {
        services.AddScoped<IHealthService, DefaultHealthService>();
        services.AddScoped<IFeaturesService, DefaultFeaturesService>();
        services.AddScoped<IDnaService, DefaultDnaService>();
        services.AddScoped<IProjectService, DefaultProjectService>();

        return services;
    }
}
