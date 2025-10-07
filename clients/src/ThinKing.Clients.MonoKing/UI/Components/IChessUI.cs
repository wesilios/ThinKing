namespace ThinKing.Clients.MonoKing.UI.Components;

/// <summary>
/// Main chess UI interface
/// </summary>
public interface IChessUI
{
    /// <summary>
    /// Runs the chess UI
    /// </summary>
    Task RunAsync(CancellationToken cancellationToken = default);
}
