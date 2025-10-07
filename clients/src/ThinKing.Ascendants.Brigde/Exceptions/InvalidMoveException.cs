namespace ThinKing.Ascendants.Brigde.Exceptions;

/// <summary>
/// Exception thrown when an invalid chess move is attempted
/// </summary>
public class InvalidMoveException : ChessException
{
    public string Move { get; }
    
    public InvalidMoveException(string move, string reason) 
        : base($"Invalid move '{move}': {reason}")
    {
        Move = move;
    }
    
    public InvalidMoveException(string move, string reason, Exception innerException) 
        : base($"Invalid move '{move}': {reason}", innerException)
    {
        Move = move;
    }
}
