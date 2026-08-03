using System.Text.Json.Serialization;
using VisionTech.Domain.Exceptions;

namespace VisionTech.Domain.Entities;

/// <summary>
/// Represents a user in the system
/// </summary>
public class User
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Username { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string? FirstName { get; private set; }
    public string? LastName { get; private set; }
    public string? AvatarUrl { get; private set; }
    public UserStatus Status { get; private set; } = UserStatus.Pending;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    // Private constructor for EF Core
    private User() { }

    // Factory method for creating new users
    public static User Create(string username, string email, string? firstName = null, string? lastName = null)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new DomainException("Username cannot be empty");
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email cannot be empty");
        if (!IsValidEmail(email))
            throw new DomainException("Invalid email format");

        return new User
        {
            Username = username.ToLowerInvariant(),
            Email = email.ToLowerInvariant(),
            FirstName = firstName,
            LastName = lastName,
            Status = UserStatus.Active
        };
    }

    public void UpdatePersonalInfo(string? firstName, string? lastName, string? avatarUrl)
    {
        FirstName = firstName;
        LastName = lastName;
        AvatarUrl = avatarUrl;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (Status == UserStatus.Deleted)
            throw new DomainException("Cannot activate a deleted user");
        Status = UserStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Suspend()
    {
        if (Status == UserStatus.Deleted)
            throw new DomainException("Cannot suspend a deleted user");
        Status = UserStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        Status = UserStatus.Deleted;
        DeletedAt = DateTime.UtcNow;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserStatus
{
    Pending,
    Active,
    Suspended,
    Deleted
}
