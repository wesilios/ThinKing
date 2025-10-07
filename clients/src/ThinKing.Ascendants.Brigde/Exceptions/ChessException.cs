namespace ThinKing.Ascendants.Brigde.Exceptions;

/// <summary>
/// Base exception for chess-related errors
/// </summary>
public abstract class ChessException : Exception
{
    protected ChessException(string message) : base(message) { }
    
    protected ChessException(string message, Exception innerException) : base(message, innerException) { }
}
