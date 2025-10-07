using ThinKing.Sovereign.Application;
using ThinKing.Sovereign.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ThinKing.Sovereign.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static void AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataAccessServices(configuration);
        services.AddApplicationServices();
    }
    
    private static void AddApplicationServices(this IServiceCollection services)
    {
        // Register Query Services (the Infrastructure implementations)

        // Register Repositories (the Infrastructure implementations)
        
        // Register the Dispatcher
        services.AddScoped<IDispatcher, Dispatcher>();
        
        // Register Query/Command Handlers
    }

    private static void AddDataAccessServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ThinKingSovereignDb");

        services.AddDbContextFactory<ThinKingSovereignDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<IThinKingSovereignConnectionFactory, ThinKingSovereignConnectionFactory>(_ =>
            new ThinKingSovereignConnectionFactory(connectionString));
    }
}