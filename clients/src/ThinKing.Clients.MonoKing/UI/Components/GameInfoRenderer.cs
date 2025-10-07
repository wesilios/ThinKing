using Spectre.Console;
using Spectre.Console.Rendering;
using ThinKing.Ascendants.Brigde.Models.Entities;
using ThinKing.Ascendants.Brigde.Models.Enums;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Renders game information and status
/// </summary>
public class GameInfoRenderer : IGameInfoRenderer
{
    public IRenderable RenderGameHeader(Game game)
    {
        var panel = new Panel(
            new Markup($"[bold yellow]** MonoKing Client **[/]"))
            .Border(BoxBorder.Double)
            .BorderColor(Color.Yellow)
            .Padding(0, 0);

        return panel;
    }

    public IRenderable RenderGameStatus(Game game)
    {
        var grid = new Grid()
            .AddColumn(new GridColumn().NoWrap().PadRight(2))
            .AddColumn(new GridColumn().NoWrap());

        // Game ID and current player
        var currentPlayerInfo = GetCurrentPlayerInfo(game);
        grid.AddRow(
            $"Game ID: [bold yellow]{game.Id}[/]",
            $"Player: {currentPlayerInfo}"
        );

        // Game status and move information
        var statusInfo = GetGameStatusInfo(game);
        var moveInfo = $"Full Move: {game.FullMoveNumber} | Half Move Clock: {game.HalfMoveClock}";
        grid.AddRow(
            $"Status: {statusInfo}",
            moveInfo
        );

        var panel = new Panel(grid)
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Grey)
            .Padding(1, 0);

        return panel;
    }

    private string GetCurrentPlayerInfo(Game game)
    {
        var currentPlayer = game.CurrentPlayer;
        if (currentPlayer == null)
        {
            return "[dim]No player assigned[/]";
        }

        var colorMarkup = game.CurrentTurn == PlayerColor.White ? "[bold white]White[/]" : "[bold black]Black[/]";
        var connectionStatus = currentPlayer.IsConnected ? "[green]●[/]" : "[red]●[/]";
        
        return $"{colorMarkup} ({currentPlayer.Name}) {connectionStatus}";
    }

    private string GetGameStatusInfo(Game game)
    {
        var statusColor = game.Status switch
        {
            GameStatus.WaitingForPlayers => "yellow",
            GameStatus.InProgress => "green",
            GameStatus.Checkmate => "red",
            GameStatus.Stalemate => "orange",
            GameStatus.Draw => "blue",
            GameStatus.Resigned => "red",
            GameStatus.Timeout => "red",
            GameStatus.Abandoned => "grey",
            _ => "white"
        };

        var statusText = game.Status switch
        {
            GameStatus.WaitingForPlayers => "Waiting for Players",
            GameStatus.InProgress => "Ongoing",
            GameStatus.Checkmate => "Checkmate",
            GameStatus.Stalemate => "Stalemate",
            GameStatus.Draw => "Draw",
            GameStatus.Resigned => "Resigned",
            GameStatus.Timeout => "Timeout",
            GameStatus.Abandoned => "Abandoned",
            _ => game.Status.ToString()
        };

        return $"[bold {statusColor}]{statusText}[/]";
    }
}
