namespace VisionTech.Domain.Entities;

/// <summary>
/// Represents a WebSocket connection session
/// </summary>
public class WebSocketConnection
{
    public string ConnectionId { get; private set; } = Guid.NewGuid().ToString();
    public Guid UserId { get; private set; }
    public DateTime ConnectedAt { get; private set; } = DateTime.UtcNow;
    public DateTime LastActiveAt { get; private set; } = DateTime.UtcNow;
    public bool IsConnected { get; private set; } = true;

    private WebSocketConnection() { }

    public static WebSocketConnection Create(Guid userId)
    {
        return new WebSocketConnection
        {
            UserId = userId
        };
    }

    public void UpdateActivity()
    {
        LastActiveAt = DateTime.UtcNow;
    }

    public void Disconnect()
    {
        IsConnected = false;
    }
}
