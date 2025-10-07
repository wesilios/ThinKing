using Spectre.Console.Rendering;
using ThinKing.Ascendants.Brigde.Models.Entities;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Interface for rendering game information
/// </summary>
public interface IGameInfoRenderer
{
    /// <summary>
    /// Renders the game header with basic information
    /// </summary>
    IRenderable RenderGameHeader(Game game);
    
    /// <summary>
    /// Renders the game status information
    /// </summary>
    IRenderable RenderGameStatus(Game game);
}
