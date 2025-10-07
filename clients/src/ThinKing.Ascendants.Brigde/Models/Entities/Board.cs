using ThinKing.Ascendants.Brigde.Models.Enums;
using ThinKing.Ascendants.Brigde.Models.ValueObjects;

namespace ThinKing.Ascendants.Brigde.Models.Entities;

/// <summary>
/// Represents a chess board with pieces
/// </summary>
public class Board
{
    private readonly Piece?[,] _squares = new Piece?[8, 8];
    
    public Board()
    {
        InitializeEmptyBoard();
    }
    
    public Board(string fenPosition)
    {
        InitializeFromFen(fenPosition);
    }
    
    /// <summary>
    /// Gets or sets a piece at the specified position
    /// </summary>
    public Piece? this[Position position]
    {
        get => GetPiece(position);
        set => SetPiece(position, value);
    }
    
    /// <summary>
    /// Gets or sets a piece at the specified file and rank
    /// </summary>
    public Piece? this[char file, int rank]
    {
        get => GetPiece(new Position(file, rank));
        set => SetPiece(new Position(file, rank), value);
    }
    
    public Piece? GetPiece(Position position)
    {
        var (fileIndex, rankIndex) = PositionToIndices(position);
        return _squares[rankIndex, fileIndex];
    }
    
    public void SetPiece(Position position, Piece? piece)
    {
        var (fileIndex, rankIndex) = PositionToIndices(position);
        _squares[rankIndex, fileIndex] = piece;
    }
    
    public bool IsEmpty(Position position) => GetPiece(position) == null;
    
    public bool HasPiece(Position position) => GetPiece(position) != null;
    
    public bool HasPiece(Position position, PlayerColor color) => 
        GetPiece(position)?.Color == color;
    
    public bool HasPiece(Position position, PieceType type) => 
        GetPiece(position)?.Type == type;
    
    public bool HasPiece(Position position, PieceType type, PlayerColor color) => 
        GetPiece(position) is { } piece && piece.Type == type && piece.Color == color;
    
    /// <summary>
    /// Gets all pieces of a specific color
    /// </summary>
    public IEnumerable<(Position Position, Piece Piece)> GetPieces(PlayerColor color)
    {
        for (int rank = 0; rank < 8; rank++)
        {
            for (int file = 0; file < 8; file++)
            {
                var piece = _squares[rank, file];
                if (piece?.Color == color)
                {
                    var position = Position.FromIndex(rank * 8 + file);
                    yield return (position, piece);
                }
            }
        }
    }
    
    /// <summary>
    /// Gets all pieces on the board
    /// </summary>
    public IEnumerable<(Position Position, Piece Piece)> GetAllPieces()
    {
        for (int rank = 0; rank < 8; rank++)
        {
            for (int file = 0; file < 8; file++)
            {
                var piece = _squares[rank, file];
                if (piece != null)
                {
                    var position = Position.FromIndex(rank * 8 + file);
                    yield return (position, piece);
                }
            }
        }
    }
    
    /// <summary>
    /// Finds the king of the specified color
    /// </summary>
    public Position? FindKing(PlayerColor color)
    {
        return GetPieces(color)
            .Where(p => p.Piece.Type == PieceType.King)
            .Select(p => (Position?)p.Position)
            .FirstOrDefault();
    }
    
    /// <summary>
    /// Creates a copy of the board
    /// </summary>
    public Board Clone()
    {
        var clone = new Board();
        for (int rank = 0; rank < 8; rank++)
        {
            for (int file = 0; file < 8; file++)
            {
                var piece = _squares[rank, file];
                if (piece != null)
                {
                    clone._squares[rank, file] = new Piece(piece.Type, piece.Color);
                }
            }
        }
        return clone;
    }
    
    private void InitializeEmptyBoard()
    {
        for (int rank = 0; rank < 8; rank++)
        {
            for (int file = 0; file < 8; file++)
            {
                _squares[rank, file] = null;
            }
        }
    }
    
    private void InitializeFromFen(string fenPosition)
    {
        InitializeEmptyBoard();
        
        var ranks = fenPosition.Split('/');
        if (ranks.Length != 8)
            throw new ArgumentException("Invalid FEN position: must have 8 ranks", nameof(fenPosition));
        
        for (int rankIndex = 0; rankIndex < 8; rankIndex++)
        {
            var rank = ranks[rankIndex];
            int fileIndex = 0;
            
            foreach (char c in rank)
            {
                if (char.IsDigit(c))
                {
                    fileIndex += int.Parse(c.ToString());
                }
                else
                {
                    var piece = CreatePieceFromFenChar(c);
                    _squares[7 - rankIndex, fileIndex] = piece; // FEN ranks are from 8 to 1
                    fileIndex++;
                }
            }
        }
    }
    
    private static Piece CreatePieceFromFenChar(char fenChar)
    {
        var color = char.IsUpper(fenChar) ? PlayerColor.White : PlayerColor.Black;
        var type = char.ToLower(fenChar) switch
        {
            'k' => PieceType.King,
            'q' => PieceType.Queen,
            'r' => PieceType.Rook,
            'b' => PieceType.Bishop,
            'n' => PieceType.Knight,
            'p' => PieceType.Pawn,
            _ => throw new ArgumentException($"Invalid FEN piece character: {fenChar}")
        };
        
        return new Piece(type, color);
    }
    
    private static (int fileIndex, int rankIndex) PositionToIndices(Position position)
    {
        return (position.File - 'a', position.Rank - 1);
    }
}
