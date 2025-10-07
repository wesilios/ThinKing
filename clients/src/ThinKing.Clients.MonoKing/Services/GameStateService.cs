using Microsoft.Extensions.Logging;
using ThinKing.Ascendants.Brigde.Models.Entities;
using ThinKing.Ascendants.Brigde.Models.ValueObjects;
using ThinKing.Clients.MonoKing.Services.Abstractions;

namespace ThinKing.Clients.MonoKing.Services;

/// <summary>
/// Implementation of game state management service
/// </summary>
public class GameStateService : IGameStateService
{
    private readonly ILogger<GameStateService> _logger;
    private readonly IMockDataService _mockDataService;
    private Game? _currentGame;

    public GameStateService(ILogger<GameStateService> logger, IMockDataService mockDataService)
    {
        _logger = logger;
        _mockDataService = mockDataService;
    }

    public Game? CurrentGame => _currentGame;

    public event EventHandler<GameStateChangedEventArgs>? GameStateChanged;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing game state service");
        
        // For now, create a mock game for demonstration
        _currentGame = await _mockDataService.CreateMockGameAsync("DEMO-GAME-001", cancellationToken);
        
        OnGameStateChanged(_currentGame, "Initialized");
        
        _logger.LogInformation("Game state service initialized with game {GameId}", _currentGame.Id);
    }

    public async Task<Game> CreateGameAsync(string gameId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating new game with ID: {GameId}", gameId);
        
        _currentGame = new Game(gameId);
        OnGameStateChanged(_currentGame, "Created");
        
        return _currentGame;
    }

    public async Task<Game> JoinGameAsync(string gameId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Joining game with ID: {GameId}", gameId);
        
        // For now, create a mock game
        _currentGame = await _mockDataService.CreateMockGameAsync(gameId, cancellationToken);
        OnGameStateChanged(_currentGame, "Joined");
        
        return _currentGame;
    }

    public async Task<bool> MakeMoveAsync(Move move, CancellationToken cancellationToken = default)
    {
        if (_currentGame == null)
        {
            _logger.LogWarning("Cannot make move: no active game");
            return false;
        }

        try
        {
            _logger.LogInformation("Making move: {Move}", move.ToUciNotation());
            
            _currentGame.MakeMove(move);
            OnGameStateChanged(_currentGame, "MoveMade");
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to make move: {Move}", move.ToUciNotation());
            return false;
        }
    }

    public async Task UpdateGameStateAsync(Game game, CancellationToken cancellationToken = default)
    {
        _currentGame = game;
        OnGameStateChanged(_currentGame, "Updated");
        
        _logger.LogDebug("Game state updated for game {GameId}", game.Id);
    }

    private void OnGameStateChanged(Game? game, string changeType)
    {
        GameStateChanged?.Invoke(this, new GameStateChangedEventArgs(game, changeType));
    }
}
