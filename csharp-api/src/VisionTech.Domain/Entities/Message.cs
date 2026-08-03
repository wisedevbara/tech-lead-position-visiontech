namespace VisionTech.Domain.Entities;

/// <summary>
/// Represents a message in the system, supporting both REST and WebSocket flows
/// </summary>
public class Message
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public string Content { get; private set; } = null!;
    public MessageType Type { get; private set; } = MessageType.Text;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }
    public Guid? ReplyToId { get; private set; }
    
    // Navigation properties
    public User User { get; private set; } = null!;
    public Message? ReplyTo { get; private set; }

    // Private constructor for EF Core
    private Message() { }

    // Factory method for creating new messages
    public static Message Create(Guid userId, string content, MessageType type = MessageType.Text, Guid? replyToId = null)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Message content cannot be empty");
        if (content.Length > 10000)
            throw new DomainException("Message content exceeds maximum length of 10000 characters");

        return new Message
        {
            UserId = userId,
            Content = content.Trim(),
            Type = type,
            ReplyToId = replyToId
        };
    }

    public void UpdateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Message content cannot be empty");
        if (content.Length > 10000)
            throw new DomainException("Message content exceeds maximum length of 10000 characters");

        Content = content.Trim();
        UpdatedAt = DateTime.UtcNow;
    }
}

public enum MessageType
{
    Text,
    Image,
    System,
    Notification
}
