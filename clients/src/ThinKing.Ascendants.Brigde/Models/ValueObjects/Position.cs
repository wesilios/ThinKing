using System.Text.RegularExpressions;

namespace ThinKing.Ascendants.Brigde.Models.ValueObjects;

/// <summary>
/// Represents a position on the chess board using algebraic notation (e.g., "e4", "a1")
/// </summary>
public readonly struct Position : IEquatable<Position>
{
    private static readonly Regex AlgebraicNotationRegex = new(@"^[a-h][1-8]$", RegexOptions.Compiled);
    
    public char File { get; }
    public int Rank { get; }
    
    public Position(char file, int rank)
    {
        if (file < 'a' || file > 'h')
            throw new ArgumentException("File must be between 'a' and 'h'", nameof(file));
        
        if (rank < 1 || rank > 8)
            throw new ArgumentException("Rank must be between 1 and 8", nameof(rank));
        
        File = file;
        Rank = rank;
    }
    
    public Position(string algebraicNotation)
    {
        if (string.IsNullOrWhiteSpace(algebraicNotation))
            throw new ArgumentException("Algebraic notation cannot be null or empty", nameof(algebraicNotation));
        
        algebraicNotation = algebraicNotation.ToLowerInvariant();
        
        if (!AlgebraicNotationRegex.IsMatch(algebraicNotation))
            throw new ArgumentException("Invalid algebraic notation format", nameof(algebraicNotation));
        
        File = algebraicNotation[0];
        Rank = int.Parse(algebraicNotation[1].ToString());
    }
    
    /// <summary>
    /// Gets the array index for this position (0-63)
    /// </summary>
    public int ToIndex() => (Rank - 1) * 8 + (File - 'a');
    
    /// <summary>
    /// Creates a Position from an array index (0-63)
    /// </summary>
    public static Position FromIndex(int index)
    {
        if (index < 0 || index > 63)
            throw new ArgumentException("Index must be between 0 and 63", nameof(index));
        
        var file = (char)('a' + (index % 8));
        var rank = (index / 8) + 1;
        
        return new Position(file, rank);
    }
    
    public override string ToString() => $"{File}{Rank}";
    
    public bool Equals(Position other) => File == other.File && Rank == other.Rank;
    
    public override bool Equals(object? obj) => obj is Position other && Equals(other);
    
    public override int GetHashCode() => HashCode.Combine(File, Rank);
    
    public static bool operator ==(Position left, Position right) => left.Equals(right);
    
    public static bool operator !=(Position left, Position right) => !left.Equals(right);
    
    public static implicit operator Position(string algebraicNotation) => new(algebraicNotation);
    
    public static implicit operator string(Position position) => position.ToString();
}
