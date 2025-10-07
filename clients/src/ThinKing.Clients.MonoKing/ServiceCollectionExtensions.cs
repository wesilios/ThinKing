using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ThinKing.Clients.MonoKing.Infrastructure;
using ThinKing.Clients.MonoKing.Services;
using ThinKing.Clients.MonoKing.Services.Abstractions;
using ThinKing.Clients.MonoKing.UI.Components;
using ThinKing.Clients.MonoKing.UI.Services;

namespace ThinKing.Clients.MonoKing;

/// <summary>
/// Extension methods for configuring MonoKing services
/// </summary>
public static class ServiceCollectionExtensions
{
    public static void AddMonoKingServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Core application services
        services.AddSingleton<IChessApplication, ChessApplication>();
        services.AddSingleton<IGameStateService, GameStateService>();
        services.AddSingleton<IMockDataService, MockDataService>();
        
        // UI Services
        services.AddSingleton<IConsoleService, ConsoleService>();
        services.AddSingleton<IBoardRenderer, BoardRenderer>();
        services.AddSingleton<IGameInfoRenderer, GameInfoRenderer>();
        services.AddSingleton<ICapturedPiecesRenderer, CapturedPiecesRenderer>();
        services.AddSingleton<IInputHandler, InputHandler>();
        
        // UI Components
        services.AddTransient<IChessUI, ChessUI>();
        
        // Configuration
        services.Configure<ChessClientOptions>(configuration.GetSection("ChessClient"));
    }
}
