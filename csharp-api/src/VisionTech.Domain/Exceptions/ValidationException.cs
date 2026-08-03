namespace VisionTech.Domain.Exceptions;

/// <summary>
/// Exception thrown when business rule validation fails
/// </summary>
public class ValidationException : DomainException
{
    public ValidationException(string message) : base(message)
    {
    }
}
