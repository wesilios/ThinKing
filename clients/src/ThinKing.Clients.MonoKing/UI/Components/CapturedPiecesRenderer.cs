using Spectre.Console;
using Spectre.Console.Rendering;
using ThinKing.Ascendants.Brigde.Models.Entities;
using ThinKing.Ascendants.Brigde.Models.Enums;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Renders captured pieces information
/// </summary>
public class CapturedPiecesRenderer : ICapturedPiecesRenderer
{
    public IRenderable RenderCapturedPieces(Game game)
    {
        var grid = new Grid()
            .AddColumn(new GridColumn().NoWrap());

        // Title
        grid.AddRow("[bold underline]CAPTURED PIECES[/]");
        grid.AddRow(""); // Empty line

        // White player's captures (pieces they captured from black)
        var whiteCaptures = game.GetCapturedPiecesByColor(PlayerColor.Black).ToList();
        var whitePoints = game.GetCapturedPiecesValue(PlayerColor.White);
        var whitePlayerName = game.WhitePlayer?.Name ?? "P1";
        var whiteCapturesText = RenderPlayerCaptures(whitePlayerName, "White", whiteCaptures, whitePoints);
        grid.AddRow(whiteCapturesText);

        // Black player's captures (pieces they captured from white)
        var blackCaptures = game.GetCapturedPiecesByColor(PlayerColor.White).ToList();
        var blackPoints = game.GetCapturedPiecesValue(PlayerColor.Black);
        var blackPlayerName = game.BlackPlayer?.Name ?? "P2";
        var blackCapturesText = RenderPlayerCaptures(blackPlayerName, "Black", blackCaptures, blackPoints);
        grid.AddRow(blackCapturesText);

        var panel = new Panel(grid)
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Grey)
            .Padding(1, 0);

        return panel;
    }

    private string RenderPlayerCaptures(string playerName, string colorName, List<Piece> capturedPieces, int points)
    {
        var colorMarkup = colorName.ToLower() == "white" ? "[bold white]" : "[bold black]";
        var playerInfo = $"{colorMarkup}{playerName} ({colorName}):[/]";

        if (!capturedPieces.Any())
        {
            return $"{playerInfo} [dim]No captures[/]";
        }

        var piecesText = string.Join(" ", capturedPieces.Select(p => p.GetUnicodeSymbol()));
        var pointsText = points > 0 ? $" [dim]+{points} Points[/]" : "";
        
        // Use different colors for captured pieces to make them stand out
        var capturedPiecesMarkup = colorName.ToLower() == "white"
            ? $"[grey]{piecesText}[/]"
            : $"[red]{piecesText}[/]";

        return $"{playerInfo} {capturedPiecesMarkup}{pointsText}";
    }
}
