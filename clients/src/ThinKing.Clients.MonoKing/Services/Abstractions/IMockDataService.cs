using ThinKing.Ascendants.Brigde.Models.Entities;

namespace ThinKing.Clients.MonoKing.Services.Abstractions;

/// <summary>
/// Service for creating mock data for testing and demonstration
/// </summary>
public interface IMockDataService
{
    /// <summary>
    /// Creates a mock game with sample data
    /// </summary>
    Task<Game> CreateMockGameAsync(string gameId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Creates a mock game with specific scenario
    /// </summary>
    Task<Game> CreateMockGameWithScenarioAsync(string gameId, MockGameScenario scenario, CancellationToken cancellationToken = default);
}

/// <summary>
/// Different mock game scenarios for testing UI
/// </summary>
public enum MockGameScenario
{
    StartingPosition,
    OnePlayerConnected,
    TwoPlayersConnected,
    MidGameWithCaptures,
    EndGamePosition
}
