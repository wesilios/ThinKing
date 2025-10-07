using ThinKing.Ascendants.Brigde.Models.Enums;

namespace ThinKing.Ascendants.Brigde.Models.ValueObjects;

/// <summary>
/// Represents a chess move in UCI (Universal Chess Interface) notation
/// </summary>
public readonly struct Move : IEquatable<Move>
{
    public Position From { get; }
    public Position To { get; }
    public PieceType? PromotionPiece { get; }
    
    public Move(Position from, Position to, PieceType? promotionPiece = null)
    {
        From = from;
        To = to;
        PromotionPiece = promotionPiece;
    }
    
    public Move(string uciNotation)
    {
        if (string.IsNullOrWhiteSpace(uciNotation))
            throw new ArgumentException("UCI notation cannot be null or empty", nameof(uciNotation));
        
        uciNotation = uciNotation.ToLowerInvariant().Trim();
        
        if (uciNotation.Length < 4 || uciNotation.Length > 5)
            throw new ArgumentException("Invalid UCI notation length", nameof(uciNotation));
        
        From = new Position(uciNotation.Substring(0, 2));
        To = new Position(uciNotation.Substring(2, 2));
        
        PromotionPiece = uciNotation.Length == 5 ? ParsePromotionPiece(uciNotation[4]) : null;
    }
    
    private static PieceType ParsePromotionPiece(char promotionChar)
    {
        return promotionChar switch
        {
            'q' => PieceType.Queen,
            'r' => PieceType.Rook,
            'b' => PieceType.Bishop,
            'n' => PieceType.Knight,
            _ => throw new ArgumentException($"Invalid promotion piece: {promotionChar}")
        };
    }
    
    private static char GetPromotionChar(PieceType pieceType)
    {
        return pieceType switch
        {
            PieceType.Queen => 'q',
            PieceType.Rook => 'r',
            PieceType.Bishop => 'b',
            PieceType.Knight => 'n',
            _ => throw new ArgumentException($"Invalid promotion piece type: {pieceType}")
        };
    }
    
    /// <summary>
    /// Returns the move in UCI notation (e.g., "e2e4", "e7e8q")
    /// </summary>
    public string ToUciNotation()
    {
        var notation = $"{From}{To}";
        if (PromotionPiece.HasValue)
            notation += GetPromotionChar(PromotionPiece.Value);
        return notation;
    }
    
    public override string ToString() => ToUciNotation();
    
    public bool Equals(Move other) => 
        From.Equals(other.From) && 
        To.Equals(other.To) && 
        PromotionPiece == other.PromotionPiece;
    
    public override bool Equals(object? obj) => obj is Move other && Equals(other);
    
    public override int GetHashCode() => HashCode.Combine(From, To, PromotionPiece);
    
    public static bool operator ==(Move left, Move right) => left.Equals(right);
    
    public static bool operator !=(Move left, Move right) => !left.Equals(right);
    
    public static implicit operator Move(string uciNotation) => new(uciNotation);
    
    public static implicit operator string(Move move) => move.ToString();
}
