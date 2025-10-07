using ThinKing.Ascendants.Brigde.Models.Enums;

namespace ThinKing.Ascendants.Brigde.Models.Entities;

/// <summary>
/// Represents a chess piece with its type and color
/// </summary>
public class Piece : IEquatable<Piece>
{
    public PieceType Type { get; }
    public PlayerColor Color { get; }
    
    public Piece(PieceType type, PlayerColor color)
    {
        Type = type;
        Color = color;
    }
    
    /// <summary>
    /// Gets the point value of the piece for scoring
    /// </summary>
    public int GetPointValue()
    {
        return Type switch
        {
            PieceType.Pawn => 1,
            PieceType.Knight => 3,
            PieceType.Bishop => 3,
            PieceType.Rook => 5,
            PieceType.Queen => 9,
            PieceType.King => 0, // King has no point value as it cannot be captured
            _ => throw new ArgumentException($"Unknown piece type: {Type}")
        };
    }
    
    /// <summary>
    /// Gets the Unicode symbol for the piece
    /// </summary>
    public string GetUnicodeSymbol()
    {
        return (Color, Type) switch
        {
            (PlayerColor.White, PieceType.King) => "♔",
            (PlayerColor.White, PieceType.Queen) => "♕",
            (PlayerColor.White, PieceType.Rook) => "♖",
            (PlayerColor.White, PieceType.Bishop) => "♗",
            (PlayerColor.White, PieceType.Knight) => "♘",
            (PlayerColor.White, PieceType.Pawn) => "♙",
            (PlayerColor.Black, PieceType.King) => "♚",
            (PlayerColor.Black, PieceType.Queen) => "♛",
            (PlayerColor.Black, PieceType.Rook) => "♜",
            (PlayerColor.Black, PieceType.Bishop) => "♝",
            (PlayerColor.Black, PieceType.Knight) => "♞",
            (PlayerColor.Black, PieceType.Pawn) => "♟",
            _ => throw new ArgumentException($"Unknown piece combination: {Color} {Type}")
        };
    }
    
    /// <summary>
    /// Gets the FEN notation character for the piece
    /// </summary>
    public char GetFenNotation()
    {
        var baseChar = Type switch
        {
            PieceType.King => 'k',
            PieceType.Queen => 'q',
            PieceType.Rook => 'r',
            PieceType.Bishop => 'b',
            PieceType.Knight => 'n',
            PieceType.Pawn => 'p',
            _ => throw new ArgumentException($"Unknown piece type: {Type}")
        };
        
        return Color == PlayerColor.White ? char.ToUpper(baseChar) : baseChar;
    }
    
    public override string ToString() => GetUnicodeSymbol();
    
    public bool Equals(Piece? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Type == other.Type && Color == other.Color;
    }
    
    public override bool Equals(object? obj) => Equals(obj as Piece);
    
    public override int GetHashCode() => HashCode.Combine(Type, Color);
    
    public static bool operator ==(Piece? left, Piece? right) => Equals(left, right);
    
    public static bool operator !=(Piece? left, Piece? right) => !Equals(left, right);
}
