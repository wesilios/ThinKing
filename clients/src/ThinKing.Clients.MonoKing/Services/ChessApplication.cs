using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ThinKing.Clients.MonoKing.Infrastructure;
using ThinKing.Clients.MonoKing.Services.Abstractions;
using ThinKing.Clients.MonoKing.UI.Components;

namespace ThinKing.Clients.MonoKing.Services;

/// <summary>
/// Main application service that orchestrates the chess client
/// </summary>
public class ChessApplication : IChessApplication
{
    private readonly ILogger<ChessApplication> _logger;
    private readonly ChessClientOptions _options;
    private readonly IChessUI _chessUI;
    private readonly IGameStateService _gameStateService;

    public ChessApplication(
        ILogger<ChessApplication> logger,
        IOptions<ChessClientOptions> options,
        IChessUI chessUI,
        IGameStateService gameStateService)
    {
        _logger = logger;
        _options = options.Value;
        _chessUI = chessUI;
        _gameStateService = gameStateService;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting MonoKing Chess Client");
        _logger.LogInformation("Player: {PlayerName}", _options.PlayerName);
        _logger.LogInformation("Server: {ServerEndpoint}", _options.ServerEndpoint);

        try
        {
            // Initialize the game state service
            await _gameStateService.InitializeAsync(cancellationToken);

            // Start the UI
            await _chessUI.RunAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("Application shutdown requested");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while running the application");
            throw;
        }
        finally
        {
            _logger.LogInformation("MonoKing Chess Client stopped");
        }
    }
}
