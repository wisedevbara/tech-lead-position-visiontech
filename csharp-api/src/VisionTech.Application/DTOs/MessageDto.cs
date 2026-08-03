using VisionTech.Domain.Entities;

namespace VisionTech.Application.DTOs;

/// <summary>
/// Data Transfer Object for Message operations
/// </summary>
public class MessageDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string? Username { get; set; }
    public string Content { get; set; } = null!;
    public string Type { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? ReplyToId { get; set; }
}

public class CreateMessageRequest
{
    public Guid UserId { get; set; }
    public string Content { get; set; } = null!;
    public string Type { get; set; } = "Text";
    public Guid? ReplyToId { get; set; }
}

public class UpdateMessageRequest
{
    public string Content { get; set; } = null!;
}

public class WebSocketMessageDto
{
    public string Type { get; set; } = null!;
    public string Content { get; set; } = null!;
    public Guid? UserId { get; set; }
    public string? Username { get; set; }
    public DateTime? Timestamp { get; set; }
    public Guid? MessageId { get; set; }
    public Guid? ReplyToId { get; set; }
}

// Static mapping helper
public static class MessageMapper
{
    public static MessageDto ToDto(Message message, string? username = null)
    {
        return new MessageDto
        {
            Id = message.Id,
            UserId = message.UserId,
            Username = username,
            Content = message.Content,
            Type = message.Type.ToString(),
            CreatedAt = message.CreatedAt,
            UpdatedAt = message.UpdatedAt,
            ReplyToId = message.ReplyToId
        };
    }

    public static Message ToEntity(CreateMessageRequest request)
    {
        var type = Enum.TryParse<MessageType>(request.Type, true, out var parsed) 
            ? parsed : MessageType.Text;
        
        return Message.Create(request.UserId, request.Content, type, request.ReplyToId);
    }
}
