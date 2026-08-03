using System.Text.Json;
using VisionTech.Application.DTOs;

namespace VisionTech.Application.Services;

/// <summary>
/// Service for managing WebSocket connections and real-time messaging
/// This is a pure C# service without HTTP dependencies
/// </summary>
public interface IWebSocketService
{
    Task OnConnectedAsync(string connectionId, Guid userId);
    Task OnDisconnectedAsync(string connectionId);
    Task BroadcastMessageAsync(WebSocketMessageDto message, CancellationToken ct = default);
    Task SendMessageToConnectionAsync(string connectionId, WebSocketMessageDto message, CancellationToken ct = default);
    Task<IEnumerable<string>> GetActiveConnectionsAsync();
    Task<WebSocketMessageDto> ParseMessageAsync(string rawMessage);
    Task SaveMessageAsync(WebSocketMessageDto message, CancellationToken ct = default);
}

public class WebSocketService : IWebSocketService
{
    private readonly ConcurrentDictionary<string, WebSocketConnection> _connections;
    private readonly IMessageRepository _messageRepository;
    private readonly IUserRepository _userRepository;

    public WebSocketService(IMessageRepository messageRepository, IUserRepository userRepository)
    {
        _connections = new ConcurrentDictionary<string, WebSocketConnection>();
        _messageRepository = messageRepository ?? throw new ArgumentNullException(nameof(messageRepository));
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
    }

    public async Task OnConnectedAsync(string connectionId, Guid userId)
    {
        await Task.CompletedTask;
        
        var connection = WebSocketConnection.Create(userId);
        _connections[connectionId] = connection;
    }

    public async Task OnDisconnectedAsync(string connectionId)
    {
        await Task.CompletedTask;
        
        if (_connections.TryRemove(connectionId, out var connection))
        {
            connection.Disconnect();
        }
    }

    public async Task BroadcastMessageAsync(WebSocketMessageDto message, CancellationToken ct = default)
    {
        await Task.CompletedTask;
        // Broadcasting is handled by the WebSocket middleware
    }

    public async Task SendMessageToConnectionAsync(string connectionId, WebSocketMessageDto message, CancellationToken ct = default)
    {
        await Task.CompletedTask;
        // Delivery is handled by the WebSocket middleware
    }

    public Task<IEnumerable<string>> GetActiveConnectionsAsync()
    {
        return Task.FromResult(_connections.Keys.AsEnumerable());
    }

    public async Task<WebSocketMessageDto> ParseMessageAsync(string rawMessage)
    {
        if (string.IsNullOrWhiteSpace(rawMessage))
            throw new ArgumentException("Message cannot be empty", nameof(rawMessage));

        try
        {
            var dto = JsonSerializer.Deserialize<WebSocketMessageDto>(rawMessage, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (dto is null)
                throw new ArgumentException("Invalid message format", nameof(rawMessage));

            dto.Timestamp ??= DateTime.UtcNow;
            return dto;
        }
        catch (JsonException ex)
        {
            throw new ArgumentException($"Invalid JSON format: {ex.Message}", nameof(rawMessage));
        }
    }

    public async Task SaveMessageAsync(WebSocketMessageDto message, CancellationToken ct = default)
    {
        if (message.UserId.HasValue)
        {
            var createRequest = new CreateMessageRequest
            {
                UserId = message.UserId.Value,
                Content = message.Content,
                Type = message.Type,
                ReplyToId = message.ReplyToId
            };

            await _messageRepository.CreateAsync(MessageMapper.ToEntity(createRequest), ct);
        }
    }
}
