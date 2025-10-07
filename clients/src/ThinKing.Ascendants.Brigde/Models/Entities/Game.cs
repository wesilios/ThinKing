using ThinKing.Ascendants.Brigde.Models.Enums;
using ThinKing.Ascendants.Brigde.Models.ValueObjects;

namespace ThinKing.Ascendants.Brigde.Models.Entities;

/// <summary>
/// Represents a chess game
/// </summary>
public class Game
{
    private readonly List<Move> _moveHistory = new();
    private readonly List<Piece> _capturedPieces = new();
    
    public string Id { get; }
    public Board Board { get; private set; }
    public Player? WhitePlayer { get; set; }
    public Player? BlackPlayer { get; set; }
    public PlayerColor CurrentTurn { get; private set; }
    public GameStatus Status { get; private set; }
    public DateTime CreatedAt { get; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? EndedAt { get; private set; }
    public int FullMoveNumber { get; private set; }
    public int HalfMoveClock { get; private set; }
    
    public Game(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Game ID cannot be null or empty", nameof(id));
        
        Id = id;
        Board = new Board();
        CurrentTurn = PlayerColor.White;
        Status = GameStatus.WaitingForPlayers;
        CreatedAt = DateTime.UtcNow;
        FullMoveNumber = 1;
        HalfMoveClock = 0;
        
        InitializeStandardBoard();
    }
    
    public Game(string id, string fenPosition) : this(id)
    {
        Board = new Board(fenPosition);
    }
    
    public IReadOnlyList<Move> MoveHistory => _moveHistory.AsReadOnly();
    public IReadOnlyList<Piece> CapturedPieces => _capturedPieces.AsReadOnly();
    
    public Move? LastMove => _moveHistory.LastOrDefault();
    
    public Player? CurrentPlayer => CurrentTurn == PlayerColor.White ? WhitePlayer : BlackPlayer;
    
    public Player? OpponentPlayer => CurrentTurn == PlayerColor.White ? BlackPlayer : WhitePlayer;
    
    public bool IsPlayerConnected(PlayerColor color)
    {
        var player = color == PlayerColor.White ? WhitePlayer : BlackPlayer;
        return player?.IsConnected == true;
    }
    
    public int GetConnectedPlayersCount()
    {
        int count = 0;
        if (WhitePlayer?.IsConnected == true) count++;
        if (BlackPlayer?.IsConnected == true) count++;
        return count;
    }
    
    public void AddPlayer(Player player)
    {
        if (player.Color == PlayerColor.White)
        {
            if (WhitePlayer != null)
                throw new InvalidOperationException("White player already assigned");
            WhitePlayer = player;
        }
        else
        {
            if (BlackPlayer != null)
                throw new InvalidOperationException("Black player already assigned");
            BlackPlayer = player;
        }
        
        if (WhitePlayer != null && BlackPlayer != null && Status == GameStatus.WaitingForPlayers)
        {
            Status = GameStatus.InProgress;
            StartedAt = DateTime.UtcNow;
        }
    }
    
    public void MakeMove(Move move)
    {
        if (Status != GameStatus.InProgress)
            throw new InvalidOperationException("Cannot make move: game is not in progress");
        
        var piece = Board.GetPiece(move.From);
        if (piece == null)
            throw new InvalidOperationException($"No piece at position {move.From}");
        
        if (piece.Color != CurrentTurn)
            throw new InvalidOperationException($"It's not {piece.Color}'s turn");
        
        // Capture piece if present
        var capturedPiece = Board.GetPiece(move.To);
        if (capturedPiece != null)
        {
            _capturedPieces.Add(capturedPiece);
            HalfMoveClock = 0; // Reset on capture
        }
        else if (piece.Type == PieceType.Pawn)
        {
            HalfMoveClock = 0; // Reset on pawn move
        }
        else
        {
            HalfMoveClock++;
        }
        
        // Move the piece
        Board.SetPiece(move.To, piece);
        Board.SetPiece(move.From, null);
        
        // Handle pawn promotion
        if (move.PromotionPiece.HasValue)
        {
            Board.SetPiece(move.To, new Piece(move.PromotionPiece.Value, piece.Color));
        }
        
        _moveHistory.Add(move);
        
        // Switch turns
        CurrentTurn = CurrentTurn == PlayerColor.White ? PlayerColor.Black : PlayerColor.White;
        
        if (CurrentTurn == PlayerColor.White)
        {
            FullMoveNumber++;
        }
        
        // Update player activity
        CurrentPlayer?.UpdateActivity();
    }
    
    public void EndGame(GameStatus endStatus)
    {
        if (Status == GameStatus.InProgress)
        {
            Status = endStatus;
            EndedAt = DateTime.UtcNow;
        }
    }
    
    public void Resign(PlayerColor resigningPlayer)
    {
        Status = GameStatus.Resigned;
        EndedAt = DateTime.UtcNow;
    }
    
    public int GetCapturedPiecesValue(PlayerColor capturedBy)
    {
        return _capturedPieces
            .Where(p => p.Color != capturedBy)
            .Sum(p => p.GetPointValue());
    }
    
    public IEnumerable<Piece> GetCapturedPiecesByColor(PlayerColor capturedPieceColor)
    {
        return _capturedPieces.Where(p => p.Color == capturedPieceColor);
    }
    
    private void InitializeStandardBoard()
    {
        // Initialize standard chess starting position
        var startingFen = "rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR";
        Board = new Board(startingFen);
    }
}
