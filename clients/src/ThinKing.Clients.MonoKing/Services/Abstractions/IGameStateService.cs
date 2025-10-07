using ThinKing.Ascendants.Brigde.Models.Entities;
using ThinKing.Ascendants.Brigde.Models.ValueObjects;

namespace ThinKing.Clients.MonoKing.Services.Abstractions;

/// <summary>
/// Service for managing the current game state
/// </summary>
public interface IGameStateService
{
    /// <summary>
    /// Current game instance
    /// </summary>
    Game? CurrentGame { get; }
    
    /// <summary>
    /// Event raised when the game state changes
    /// </summary>
    event EventHandler<GameStateChangedEventArgs>? GameStateChanged;
    
    /// <summary>
    /// Initializes the game state service
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Creates a new game
    /// </summary>
    Task<Game> CreateGameAsync(string gameId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Joins an existing game
    /// </summary>
    Task<Game> JoinGameAsync(string gameId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Makes a move in the current game
    /// </summary>
    Task<bool> MakeMoveAsync(Move move, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Updates the current game state
    /// </summary>
    Task UpdateGameStateAsync(Game game, CancellationToken cancellationToken = default);
}

/// <summary>
/// Event arguments for game state changes
/// </summary>
public class GameStateChangedEventArgs : EventArgs
{
    public Game? Game { get; }
    public string ChangeType { get; }
    
    public GameStateChangedEventArgs(Game? game, string changeType)
    {
        Game = game;
        ChangeType = changeType;
    }
}
