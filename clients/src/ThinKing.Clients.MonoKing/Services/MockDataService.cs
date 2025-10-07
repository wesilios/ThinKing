using Microsoft.Extensions.Logging;
using ThinKing.Ascendants.Brigde.Models.Entities;
using ThinKing.Ascendants.Brigde.Models.Enums;
using ThinKing.Ascendants.Brigde.Models.ValueObjects;
using ThinKing.Clients.MonoKing.Services.Abstractions;

namespace ThinKing.Clients.MonoKing.Services;

/// <summary>
/// Service for creating mock data for testing and demonstration
/// </summary>
public class MockDataService : IMockDataService
{
    private readonly ILogger<MockDataService> _logger;

    public MockDataService(ILogger<MockDataService> logger)
    {
        _logger = logger;
    }

    public async Task<Game> CreateMockGameAsync(string gameId, CancellationToken cancellationToken = default)
    {
        return await CreateMockGameWithScenarioAsync(gameId, MockGameScenario.MidGameWithCaptures, cancellationToken);
    }

    public async Task<Game> CreateMockGameWithScenarioAsync(string gameId, MockGameScenario scenario, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Creating mock game {GameId} with scenario {Scenario}", gameId, scenario);

        var game = scenario switch
        {
            MockGameScenario.StartingPosition => CreateStartingPositionGame(gameId),
            MockGameScenario.OnePlayerConnected => CreateOnePlayerGame(gameId),
            MockGameScenario.TwoPlayersConnected => CreateTwoPlayerGame(gameId),
            MockGameScenario.MidGameWithCaptures => CreateMidGameWithCaptures(gameId),
            MockGameScenario.EndGamePosition => CreateEndGamePosition(gameId),
            _ => CreateStartingPositionGame(gameId)
        };

        return await Task.FromResult(game);
    }

    private Game CreateStartingPositionGame(string gameId)
    {
        var game = new Game(gameId);
        return game;
    }

    private Game CreateOnePlayerGame(string gameId)
    {
        var game = new Game(gameId);
        var whitePlayer = new Player("player1", "Alice", PlayerColor.White);
        whitePlayer.Connect();
        game.AddPlayer(whitePlayer);
        return game;
    }

    private Game CreateTwoPlayerGame(string gameId)
    {
        var game = new Game(gameId);
        
        var whitePlayer = new Player("player1", "Alice", PlayerColor.White);
        var blackPlayer = new Player("player2", "Bob", PlayerColor.Black);
        
        whitePlayer.Connect();
        blackPlayer.Connect();
        
        game.AddPlayer(whitePlayer);
        game.AddPlayer(blackPlayer);
        
        return game;
    }

    private Game CreateMidGameWithCaptures(string gameId)
    {
        var game = CreateTwoPlayerGame(gameId);
        
        // Make some moves to create a mid-game position with captures
        var moves = new[]
        {
            new Move("e2", "e4"),
            new Move("e7", "e5"),
            new Move("g1", "f3"),
            new Move("b8", "c6"),
            new Move("f1", "c4"),
            new Move("f8", "c5"),
            new Move("d2", "d3"),
            new Move("d7", "d6"),
            new Move("f3", "e5"), // Capture pawn
            new Move("c6", "e5"), // Recapture
            new Move("c4", "f7"), // Capture pawn (check)
            new Move("e8", "f7")  // King takes bishop
        };

        foreach (var move in moves)
        {
            try
            {
                game.MakeMove(move);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to make mock move {Move}", move.ToUciNotation());
            }
        }

        return game;
    }

    private Game CreateEndGamePosition(string gameId)
    {
        // Create a simple endgame position
        var fenPosition = "8/8/8/8/8/3k4/3P4/3K4"; // King and pawn endgame
        var game = new Game(gameId, fenPosition);
        
        var whitePlayer = new Player("player1", "Alice", PlayerColor.White);
        var blackPlayer = new Player("player2", "Bob", PlayerColor.Black);
        
        whitePlayer.Connect();
        blackPlayer.Connect();
        
        game.AddPlayer(whitePlayer);
        game.AddPlayer(blackPlayer);
        
        return game;
    }
}
