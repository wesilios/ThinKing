namespace ThinKing.Ascendants.Brigde.Models.Enums;

/// <summary>
/// Represents the current status of a chess game
/// </summary>
public enum GameStatus
{
    WaitingForPlayers = 0,
    InProgress = 1,
    Checkmate = 2,
    Stalemate = 3,
    Draw = 4,
    Resigned = 5,
    Timeout = 6,
    Abandoned = 7
}
