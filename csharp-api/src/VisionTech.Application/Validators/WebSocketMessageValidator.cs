using VisionTech.Application.DTOs;
using VisionTech.Domain.Entities;

namespace VisionTech.Application.Validators;

using FluentValidation;

/// <summary>
/// Validator for WebSocket messages
/// </summary>
public class WebSocketMessageValidator : AbstractValidator<WebSocketMessageDto>
{
    public WebSocketMessageValidator()
    {
        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Type is required")
            .Must(type => new[] { "Text", "Image", "System", "Notification" }
                .Contains(type, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid message type. Valid types: Text, Image, System, Notification");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content is required")
            .MaximumLength(10000).WithMessage("Content must not exceed 10000 characters")
            .When(x => x.Type != "System");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required")
            .When(x => x.Type != "System");

        RuleFor(x => x.Timestamp)
            .NotEmpty().WithMessage("Timestamp is required");
    }
}
