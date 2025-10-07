using Microsoft.Extensions.Logging;
using ThinKing.Ascendants.Brigde.Models.ValueObjects;
using ThinKing.Clients.MonoKing.UI.Services;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Handles user input for the chess application
/// </summary>
public class InputHandler : IInputHandler
{
    private readonly ILogger<InputHandler> _logger;
    private readonly IConsoleService _consoleService;

    public InputHandler(ILogger<InputHandler> logger, IConsoleService consoleService)
    {
        _logger = logger;
        _consoleService = consoleService;
    }

    public async Task<Move?> PromptForMoveAsync(CancellationToken cancellationToken = default)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                var input = _consoleService.Prompt("[cyan]Enter move (UCI, e.g., e2e4) or 'quit' to exit:[/] ");
                
                if (string.IsNullOrWhiteSpace(input))
                    continue;

                input = input.Trim().ToLowerInvariant();

                if (input == "quit" || input == "exit" || input == "q")
                {
                    return null;
                }

                // Try to parse as UCI move
                var move = new Move(input);
                _logger.LogDebug("Parsed move: {Move}", move.ToUciNotation());
                return move;
            }
            catch (ArgumentException ex)
            {
                _consoleService.WriteMarkupLine($"[red]Invalid move format: {ex.Message}[/]");
                _consoleService.WriteMarkupLine("[yellow]Please use UCI notation (e.g., e2e4, e7e8q for promotion)[/]");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing move input");
                _consoleService.WriteMarkupLine("[red]An error occurred while parsing the move. Please try again.[/]");
            }
        }

        return null;
    }

    public async Task<string> PromptForCommandAsync(CancellationToken cancellationToken = default)
    {
        var commands = new[]
        {
            "Play Move",
            "Show Game Info",
            "Show Captured Pieces",
            "Refresh Board",
            "Change Scenario",
            "Quit"
        };

        var selection = _consoleService.SelectionPrompt(
            "[green]What would you like to do?[/]",
            commands);

        return selection;
    }
}
