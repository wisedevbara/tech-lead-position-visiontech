using VisionTech.Domain.Entities;
using VisionTech.Domain.Exceptions;

namespace VisionTech.Domain.Interfaces;

/// <summary>
/// Repository interface for message operations
/// </summary>
public interface IMessageRepository
{
    Task<Message?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<Message>> GetRecentAsync(int limit = 50, CancellationToken ct = default);
    Task<IEnumerable<Message>> GetByUserIdAsync(Guid userId, int limit = 50, CancellationToken ct = default);
    Task<Message> CreateAsync(Message message, CancellationToken ct = default);
    Task UpdateAsync(Message message, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken ct = default);
}
