namespace ThinKing.Ascendants.Brigde.Exceptions;

/// <summary>
/// Exception thrown when an operation is attempted on a game in an invalid state
/// </summary>
public class GameStateException : ChessException
{
    public string GameId { get; }
    public string CurrentState { get; }
    
    public GameStateException(string gameId, string currentState, string operation) 
        : base($"Cannot perform '{operation}' on game '{gameId}' in state '{currentState}'")
    {
        GameId = gameId;
        CurrentState = currentState;
    }
    
    public GameStateException(string gameId, string currentState, string operation, Exception innerException) 
        : base($"Cannot perform '{operation}' on game '{gameId}' in state '{currentState}'", innerException)
    {
        GameId = gameId;
        CurrentState = currentState;
    }
}
