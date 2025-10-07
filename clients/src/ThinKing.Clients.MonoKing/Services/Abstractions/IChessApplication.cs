namespace ThinKing.Clients.MonoKing.Services.Abstractions;

/// <summary>
/// Main application interface for the chess client
/// </summary>
public interface IChessApplication
{
    /// <summary>
    /// Runs the chess application
    /// </summary>
    Task RunAsync(CancellationToken cancellationToken = default);
}
