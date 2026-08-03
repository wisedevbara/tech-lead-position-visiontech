using VisionTech.Domain.Entities;
using VisionTech.Domain.Exceptions;

namespace VisionTech.Domain.Interfaces;

/// <summary>
/// Repository interface for WebSocket connection management
/// </summary>
public interface IWebSocketRepository
{
    Task<WebSocketConnection?> GetByConnectionIdAsync(string connectionId, CancellationToken ct = default);
    Task<IEnumerable<WebSocketConnection>> GetActiveConnectionsAsync(CancellationToken ct = default);
    Task AddAsync(WebSocketConnection connection, CancellationToken ct = default);
    Task UpdateAsync(WebSocketConnection connection, CancellationToken ct = default);
    Task RemoveAsync(string connectionId, CancellationToken ct = default);
    Task<IEnumerable<WebSocketConnection>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
}
