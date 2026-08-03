using Microsoft.EntityFrameworkCore;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Interfaces;

namespace VisionTech.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for message operations
/// </summary>
public class MessageRepository : IMessageRepository
{
    private readonly Data.AppDbContext _context;

    public MessageRepository(Data.AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Message?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Messages
            .Include(m => m.User)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public async Task<IEnumerable<Message>> GetRecentAsync(int limit = 50, CancellationToken ct = default)
    {
        return await _context.Messages
            .Include(m => m.User)
            .OrderByDescending(m => m.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Message>> GetByUserIdAsync(Guid userId, int limit = 50, CancellationToken ct = default)
    {
        return await _context.Messages
            .Include(m => m.User)
            .Where(m => m.UserId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);
    }

    public async Task<Message> CreateAsync(Message message, CancellationToken ct = default)
    {
        await _context.Messages.AddAsync(message, ct);
        await _context.SaveChangesAsync(ct);
        return message;
    }

    public async Task UpdateAsync(Message message, CancellationToken ct = default)
    {
        _context.Messages.Update(message);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var message = await _context.Messages.FindAsync([id], ct);
        if (message is not null)
        {
            _context.Messages.Remove(message);
            await _context.SaveChangesAsync(ct);
        }
    }

    public async Task<int> GetUnreadCountAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.Messages
            .CountAsync(m => m.UserId == userId, ct);
    }
}
