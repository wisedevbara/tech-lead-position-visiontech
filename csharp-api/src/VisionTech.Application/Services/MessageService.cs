using VisionTech.Application.DTOs;
using VisionTech.Domain.Entities;
using VisionTech.Domain.Interfaces;

namespace VisionTech.Application.Services;

/// <summary>
/// Service for managing message operations
/// </summary>
public interface IMessageService
{
    Task<MessageDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IEnumerable<MessageDto>> GetRecentAsync(int limit = 50, CancellationToken ct = default);
    Task<IEnumerable<MessageDto>> GetByUserIdAsync(Guid userId, int limit = 50, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken ct = default);
    Task<MessageDto> CreateAsync(CreateMessageRequest request, CancellationToken ct = default);
    Task<MessageDto?> UpdateAsync(Guid id, UpdateMessageRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}

public class MessageService : IMessageService
{
    private readonly IMessageRepository _messageRepository;
    private readonly IUserRepository _userRepository;

    public MessageService(IMessageRepository messageRepository, IUserRepository userRepository)
    {
        _messageRepository = messageRepository ?? throw new ArgumentNullException(nameof(messageRepository));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }

    public async Task<MessageDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var message = await _messageRepository.GetByIdAsync(id, ct);
        if (message is null)
            return null;

        var username = await GetUsernameAsync(message.UserId, ct);
        return MessageMapper.ToDto(message, username);
    }

    public async Task<IEnumerable<MessageDto>> GetRecentAsync(int limit = 50, CancellationToken ct = default)
    {
        var messages = await _messageRepository.GetRecentAsync(limit, ct);
        var result = new List<MessageDto>();

        foreach (var message in messages)
        {
            var username = await GetUsernameAsync(message.UserId, ct);
            result.Add(MessageMapper.ToDto(message, username));
        }

        return result;
    }

    public async Task<IEnumerable<MessageDto>> GetByUserIdAsync(Guid userId, int limit = 50, CancellationToken ct = default)
    {
        var messages = await _messageRepository.GetByUserIdAsync(userId, limit, ct);
        return messages.Select(m => MessageMapper.ToDto(m, null));
    }

    public async Task<int> GetUnreadCountAsync(Guid userId, CancellationToken ct = default)
    {
        return await _messageRepository.GetUnreadCountAsync(userId, ct);
    }

    public async Task<MessageDto> CreateAsync(CreateMessageRequest request, CancellationToken ct = default)
    {
        // Validate user exists
        var user = await _userRepository.GetByIdAsync(request.UserId, ct);
        if (user is null)
            throw new DomainValidationException($"User with id '{request.UserId}' not found");

        var message = Message.Create(
            request.UserId,
            request.Content,
            Enum.TryParse<MessageType>(request.Type, true, out var type) ? type : MessageType.Text,
            request.ReplyToId);

        await _messageRepository.CreateAsync(message, ct);
        return MessageMapper.ToDto(message, user.Username);
    }

    public async Task<MessageDto?> UpdateAsync(Guid id, UpdateMessageRequest request, CancellationToken ct = default)
    {
        var message = await _messageRepository.GetByIdAsync(id, ct);
        if (message is null)
            return null;

        message.UpdateContent(request.Content);
        await _messageRepository.UpdateAsync(message, ct);

        var username = await GetUsernameAsync(message.UserId, ct);
        return MessageMapper.ToDto(message, username);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var message = await _messageRepository.GetByIdAsync(id, ct);
        if (message is null)
            return false;

        await _messageRepository.DeleteAsync(id, ct);
        return true;
    }

    private async Task<string?> GetUsernameAsync(Guid userId, CancellationToken ct)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(userId, ct);
            return user?.Username;
        }
        catch
        {
            return null;
        }
    }
}

/// <summary>
/// Custom exception for domain validation errors
/// </summary>
public class DomainValidationException : DomainException
{
    public DomainValidationException(string message) : base(message)
    {
    }
}
