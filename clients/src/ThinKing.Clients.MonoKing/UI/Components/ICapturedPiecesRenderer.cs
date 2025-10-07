using Spectre.Console.Rendering;
using ThinKing.Ascendants.Brigde.Models.Entities;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Interface for rendering captured pieces
/// </summary>
public interface ICapturedPiecesRenderer
{
    /// <summary>
    /// Renders the captured pieces section
    /// </summary>
    IRenderable RenderCapturedPieces(Game game);
}
