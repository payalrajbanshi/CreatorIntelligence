using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CreatorIntelligence.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services)
    {
        services.AddScoped<ICreatorRepository, CreatorRepository>();

        return services;
    }
}