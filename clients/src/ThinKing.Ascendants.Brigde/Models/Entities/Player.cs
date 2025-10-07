using ThinKing.Ascendants.Brigde.Models.Enums;

namespace ThinKing.Ascendants.Brigde.Models.Entities;

/// <summary>
/// Represents a chess player
/// </summary>
public class Player
{
    public string Id { get; }
    public string Name { get; }
    public PlayerColor Color { get; }
    public bool IsConnected { get; set; }
    public DateTime? LastActivity { get; set; }
    
    public Player(string id, string name, PlayerColor color)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Player ID cannot be null or empty", nameof(id));
        
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Player name cannot be null or empty", nameof(name));
        
        Id = id;
        Name = name;
        Color = color;
        IsConnected = false;
        LastActivity = DateTime.UtcNow;
    }
    
    public void UpdateActivity()
    {
        LastActivity = DateTime.UtcNow;
    }
    
    public void Connect()
    {
        IsConnected = true;
        UpdateActivity();
    }
    
    public void Disconnect()
    {
        IsConnected = false;
        UpdateActivity();
    }
    
    public override string ToString() => $"{Name} ({Color})";
}
