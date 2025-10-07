using ThinKing.Ascendants.Brigde.Models.ValueObjects;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Interface for handling user input
/// </summary>
public interface IInputHandler
{
    /// <summary>
    /// Prompts the user for a chess move
    /// </summary>
    Task<Move?> PromptForMoveAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Prompts the user for a command
    /// </summary>
    Task<string> PromptForCommandAsync(CancellationToken cancellationToken = default);
}
