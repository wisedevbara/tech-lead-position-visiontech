using Microsoft.EntityFrameworkCore;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Interfaces;

namespace VisionTech.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for WebSocket connection management
/// </summary>
public class WebSocketRepository : IWebSocketRepository
{
    private readonly Data.AppDbContext _context;

    public WebSocketRepository(Data.AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<WebSocketConnection?> GetByConnectionIdAsync(string connectionId, CancellationToken ct = default)
    {
        return await _context.WebSocketConnections
            .FirstOrDefaultAsync(w => w.ConnectionId == connectionId, ct);
    }

    public async Task<IEnumerable<WebSocketConnection>> GetActiveConnectionsAsync(CancellationToken ct = default)
    {
        return await _context.WebSocketConnections
            .Where(w => w.IsConnected)
            .ToListAsync(ct);
    }

    public async Task AddAsync(WebSocketConnection connection, CancellationToken ct = default)
    {
        await _context.WebSocketConnections.AddAsync(connection, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(WebSocketConnection connection, CancellationToken ct = default)
    {
        _context.WebSocketConnections.Update(connection);
        await _context.SaveChangesAsync(ct);
    }

    public async Task RemoveAsync(string connectionId, CancellationToken ct = default)
    {
        var connection = await _context.WebSocketConnections
            .FirstOrDefaultAsync(w => w.ConnectionId == connectionId, ct);
        
        if (connection is not null)
        {
            _context.WebSocketConnections.Remove(connection);
            await _context.SaveChangesAsync(ct);
        }
    }

    public async Task<IEnumerable<WebSocketConnection>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.WebSocketConnections
            .Where(w => w.UserId == userId && w.IsConnected)
            .ToListAsync(ct);
    }
}
