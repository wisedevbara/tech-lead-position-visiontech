namespace VisionTech.Domain.Exceptions;

/// <summary>
/// Exception thrown when an entity is not found
/// </summary>
public class NotFoundException : DomainException
{
    public string EntityName { get; }
    public object? EntityId { get; }

    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string entityName, object? entityId = null) 
        : base($"Entity '{entityName}' not found{(entityId != null ? $" with id {entityId}" : "")}")
    {
        EntityName = entityName;
        EntityId = entityId;
    }
}
