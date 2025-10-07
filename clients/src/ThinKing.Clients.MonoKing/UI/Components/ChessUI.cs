using Microsoft.Extensions.Logging;
using Spectre.Console;
using Spectre.Console.Rendering;
using ThinKing.Clients.MonoKing.Services.Abstractions;
using ThinKing.Clients.MonoKing.UI.Services;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Main chess UI component that orchestrates the display
/// </summary>
public class ChessUI : IChessUI
{
    private readonly ILogger<ChessUI> _logger;
    private readonly IConsoleService _consoleService;
    private readonly IGameStateService _gameStateService;
    private readonly IBoardRenderer _boardRenderer;
    private readonly IGameInfoRenderer _gameInfoRenderer;
    private readonly ICapturedPiecesRenderer _capturedPiecesRenderer;
    private readonly IInputHandler _inputHandler;
    private readonly IMockDataService _mockDataService;

    public ChessUI(
        ILogger<ChessUI> logger,
        IConsoleService consoleService,
        IGameStateService gameStateService,
        IBoardRenderer boardRenderer,
        IGameInfoRenderer gameInfoRenderer,
        ICapturedPiecesRenderer capturedPiecesRenderer,
        IInputHandler inputHandler,
        IMockDataService mockDataService)
    {
        _logger = logger;
        _consoleService = consoleService;
        _gameStateService = gameStateService;
        _boardRenderer = boardRenderer;
        _gameInfoRenderer = gameInfoRenderer;
        _capturedPiecesRenderer = capturedPiecesRenderer;
        _inputHandler = inputHandler;
        _mockDataService = mockDataService;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting Chess UI");

        // Subscribe to game state changes
        _gameStateService.GameStateChanged += OnGameStateChanged;

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                RenderCurrentGameState();

                var command = await _inputHandler.PromptForCommandAsync(cancellationToken);
                
                if (command == "Quit")
                {
                    break;
                }

                await HandleCommandAsync(command, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation("Chess UI cancelled");
        }
        finally
        {
            _gameStateService.GameStateChanged -= OnGameStateChanged;
        }
    }

    private void RenderCurrentGameState()
    {
        _consoleService.Clear();

        var game = _gameStateService.CurrentGame;
        if (game == null)
        {
            _consoleService.WriteMarkupLine("[red]No active game[/]");
            return;
        }

        // Create the main layout
        var layout = new Layout("Root")
            .SplitRows(
                new Layout("Header").Size(3),
                new Layout("Status").Size(4),
                new Layout("Board").Size(12),
                new Layout("Captures").Size(6),
                new Layout("Footer").Size(3)
            );

        // Render components
        layout["Header"].Update(_gameInfoRenderer.RenderGameHeader(game));
        layout["Status"].Update(_gameInfoRenderer.RenderGameStatus(game));
        layout["Board"].Update(_boardRenderer.RenderBoard(game.Board, game.LastMove));
        layout["Captures"].Update(_capturedPiecesRenderer.RenderCapturedPieces(game));
        
        // Footer with last move info
        var footerContent = RenderFooter(game);
        layout["Footer"].Update(footerContent);

        _consoleService.Write(layout);
    }

    private IRenderable RenderFooter(ThinKing.Ascendants.Brigde.Models.Entities.Game game)
    {
        var grid = new Grid()
            .AddColumn(new GridColumn().NoWrap());

        var lastMoveText = game.LastMove != null
            ? $"Last Move: [bold blue]{game.LastMove.Value.ToUciNotation()}[/]"
            : "Last Move: [dim]None[/]";

        grid.AddRow(lastMoveText);

        var panel = new Panel(grid)
            .Border(BoxBorder.Rounded)
            .BorderColor(Color.Grey)
            .Padding(1, 0);

        return panel;
    }

    private async Task HandleCommandAsync(string command, CancellationToken cancellationToken)
    {
        try
        {
            switch (command)
            {
                case "Play Move":
                    await HandlePlayMoveAsync(cancellationToken);
                    break;
                case "Show Game Info":
                    await ShowGameInfoAsync();
                    break;
                case "Show Captured Pieces":
                    await ShowCapturedPiecesAsync();
                    break;
                case "Refresh Board":
                    // Just re-render, nothing special needed
                    break;
                case "Change Scenario":
                    await ChangeScenarioAsync(cancellationToken);
                    break;
                default:
                    _consoleService.WriteMarkupLine($"[yellow]Unknown command: {command}[/]");
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error handling command: {Command}", command);
            _consoleService.WriteMarkupLine($"[red]Error executing command: {ex.Message}[/]");
            _consoleService.Prompt("Press Enter to continue...");
        }
    }

    private async Task HandlePlayMoveAsync(CancellationToken cancellationToken)
    {
        var move = await _inputHandler.PromptForMoveAsync(cancellationToken);
        if (move != null)
        {
            var success = await _gameStateService.MakeMoveAsync(move.Value, cancellationToken);
            if (!success)
            {
                _consoleService.WriteMarkupLine("[red]Failed to make move. Please try again.[/]");
                _consoleService.Prompt("Press Enter to continue...");
            }
        }
    }

    private async Task ShowGameInfoAsync()
    {
        var game = _gameStateService.CurrentGame;
        if (game != null)
        {
            _consoleService.Clear();
            _consoleService.Write(_gameInfoRenderer.RenderGameStatus(game));
            _consoleService.Prompt("Press Enter to continue...");
        }
    }

    private async Task ShowCapturedPiecesAsync()
    {
        var game = _gameStateService.CurrentGame;
        if (game != null)
        {
            _consoleService.Clear();
            _consoleService.Write(_capturedPiecesRenderer.RenderCapturedPieces(game));
            _consoleService.Prompt("Press Enter to continue...");
        }
    }

    private async Task ChangeScenarioAsync(CancellationToken cancellationToken)
    {
        var scenarios = Enum.GetValues<MockGameScenario>().Select(s => s.ToString()).ToArray();
        var selectedScenario = _consoleService.SelectionPrompt("Select a scenario:", scenarios);
        
        if (Enum.TryParse<MockGameScenario>(selectedScenario, out var scenario))
        {
            var newGame = await _mockDataService.CreateMockGameWithScenarioAsync($"DEMO-{scenario}", scenario, cancellationToken);
            await _gameStateService.UpdateGameStateAsync(newGame, cancellationToken);
        }
    }

    private void OnGameStateChanged(object? sender, GameStateChangedEventArgs e)
    {
        _logger.LogDebug("Game state changed: {ChangeType}", e.ChangeType);
        // The UI will be refreshed on the next loop iteration
    }
}
