using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Domain.Repositories;
using TaskManagement.Infrastructure.Configuration;
using TaskManagement.Infrastructure.Persistence;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configure MongoDB settings
        services.Configure<MongoDbSettings>(
            configuration.GetSection("MongoDbSettings"));

        // Register MongoDB context
        services.AddSingleton<MongoDbContext>();

        // Register repositories
        services.AddScoped<ITaskRepository, TaskRepository>();

        return services;
    }
}