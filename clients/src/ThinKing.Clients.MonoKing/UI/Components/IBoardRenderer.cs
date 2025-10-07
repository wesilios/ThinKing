using Spectre.Console.Rendering;
using ThinKing.Ascendants.Brigde.Models.Entities;
using ThinKing.Ascendants.Brigde.Models.ValueObjects;

namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Interface for rendering the chess board
/// </summary>
public interface IBoardRenderer
{
    /// <summary>
    /// Renders the chess board
    /// </summary>
    IRenderable RenderBoard(Board board, Move? lastMove = null, Position? highlightPosition = null);
}
