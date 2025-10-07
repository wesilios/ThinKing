namespace ThinKing.Clients.MonoKing.Infrastructure;

/// <summary>
/// Configuration options for the chess client
/// </summary>
public class ChessClientOptions
{
    public const string SectionName = "ChessClient";
    
    /// <summary>
    /// The server endpoint for gRPC communication
    /// </summary>
    public string ServerEndpoint { get; set; } = "https://localhost:5001";
    
    /// <summary>
    /// Player name for the client
    /// </summary>
    public string PlayerName { get; set; } = "Player";
    
    /// <summary>
    /// Preferred player color (White/Black/Auto)
    /// </summary>
    public string PreferredColor { get; set; } = "Auto";
    
    /// <summary>
    /// Enable debug mode for additional logging
    /// </summary>
    public bool DebugMode { get; set; } = false;
    
    /// <summary>
    /// Auto-refresh interval in milliseconds
    /// </summary>
    public int RefreshIntervalMs { get; set; } = 1000;
    
    /// <summary>
    /// Connection timeout in seconds
    /// </summary>
    public int ConnectionTimeoutSeconds { get; set; } = 30;
}
