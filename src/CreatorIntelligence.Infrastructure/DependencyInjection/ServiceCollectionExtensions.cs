using CreatorIntelligence.Application.Abstractions.Repositories;
using CreatorIntelligence.Application.Abstractions.Services;
using CreatorIntelligence.Application.Services.Creators;
using CreatorIntelligence.Infrastructure.Persistence;
using CreatorIntelligence.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CreatorIntelligence.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration
            .GetConnectionString("CreatorIntelligence");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "CreatorIntelligence database connection string is missing.");
        }

        services.AddDbContext<CreatorIntelligenceDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<ICreatorRepository, CreatorRepository>();
        services.AddScoped<ICreatorPreferenceService, CreatorPreferenceService>();

        return services;
    }
}