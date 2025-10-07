using Spectre.Console;
using Spectre.Console.Rendering;
using ThinKing.Ascendants.Brigde.Models.Entities;
using ThinKing.Ascendants.Brigde.Models.Enums;
using ThinKing.Ascendants.Brigde.Models.ValueObjects;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Renders the chess board using Spectre.Console
/// </summary>
public class BoardRenderer : IBoardRenderer
{
    private const string LightSquareColor = "yellow";
    private const string DarkSquareColor = "red";
    private const string HighlightColor = "blue";
    private const string LastMoveColor = "green";

    public IRenderable RenderBoard(Board board, Move? lastMove = null, Position? highlightPosition = null)
    {
        var table = new Table()
            .Border(TableBorder.None)
            .HideHeaders()
            .Collapse();

        // Add columns for files (a-h) plus rank numbers
        for (var i = 0; i < 10; i++) // 8 files + 2 for rank numbers
        {
            table.AddColumn(new TableColumn("").Width(3).Centered());
        }

        // Add top file labels (A B C D E F G H)
        var topRow = new string[10];
        topRow[0] = " ";
        for (var file = 0; file < 8; file++)
        {
            topRow[file + 1] = $"[bold]{(char)('A' + file)}[/]";
        }
        topRow[9] = " ";
        table.AddRow(topRow);

        // Add board rows (8 to 1)
        for (var rank = 7; rank >= 0; rank--)
        {
            var row = new string[10];
            row[0] = $"[bold]{rank + 1}[/]"; // Rank number on the left

            for (var file = 0; file < 8; file++)
            {
                var position = new Position((char)('a' + file), rank + 1);
                var piece = board.GetPiece(position);
                var isLightSquare = (file + rank) % 2 == 0;
                
                var backgroundColor = GetSquareColor(position, isLightSquare, lastMove, highlightPosition);
                var pieceSymbol = piece is not null ? $" {piece.GetUnicodeSymbol()} " : "    ";
                var pieceColor = GetPieceColor(piece);
                
                row[file + 1] = $"[{pieceColor} on {backgroundColor}]{pieceSymbol}[/]";
            }

            row[9] = $"[bold]{rank + 1}[/]"; // Rank number on the right
            table.AddRow(row);
        }

        // Add bottom file labels (A B C D E F G H)
        var bottomRow = new string[10];
        bottomRow[0] = " ";
        for (var file = 0; file < 8; file++)
        {
            bottomRow[file + 1] = $"[bold]{(char)('A' + file)}[/]";
        }
        bottomRow[9] = " ";
        table.AddRow(bottomRow);

        return table;
    }

    private string GetSquareColor(Position position, bool isLightSquare, Move? lastMove, Position? highlightPosition)
    {
        // Priority: highlight > last move > normal square color
        if (highlightPosition.HasValue && position == highlightPosition.Value)
        {
            return HighlightColor;
        }

        if (lastMove != null && (position == lastMove.Value.From || position == lastMove.Value.To))
        {
            return LastMoveColor;
        }

        return isLightSquare ? LightSquareColor : DarkSquareColor;
    }

    private string GetPieceColor(Piece? piece)
    {
        if (piece == null) return "default";
        
        return piece.Color switch
        {
            PlayerColor.White => "white",
            PlayerColor.Black => "black",
            _ => "default"
        };
    }
}
