using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisionTech.Application.DTOs;
using VisionTech.Application.Services;
using VisionTech.Domain.Exceptions;

namespace VisionTech.Api.Controllers;

/// <summary>
/// Controller for managing messages
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _messageService;
    private readonly ILogger<MessagesController> _logger;

    public MessagesController(IMessageService messageService, ILogger<MessagesController> logger)
    {
        _messageService = messageService ?? throw new ArgumentNullException(nameof(messageService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get a specific message by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(MessageDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<MessageDto?>> GetById(Guid id)
    {
        _logger.LogDebug("Getting message by ID: {MessageId}", id);
        
        var message = await _messageService.GetByIdAsync(id);
        if (message is null)
            return NotFound(new { Message = $"Message with ID {id} not found" });

        return Ok(message);
    }

    /// <summary>
    /// Get recent messages
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MessageDto>), 200)]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetRecent([FromQuery] int limit = 50)
    {
        _logger.LogDebug("Getting recent messages with limit: {Limit}", limit);
        
        var messages = await _messageService.GetRecentAsync(Math.Min(limit, 100));
        return Ok(messages);
    }

    /// <summary>
    /// Get messages by user ID
    /// </summary>
    [HttpGet("user/{userId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<MessageDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<IEnumerable<MessageDto>>> GetByUserId(Guid userId, [FromQuery] int limit = 50)
    {
        _logger.LogDebug("Getting messages for user: {UserId}", userId);
        
        var messages = await _messageService.GetByUserIdAsync(userId, Math.Min(limit, 100));
        return Ok(messages);
    }

    /// <summary>
    /// Get unread message count for a user
    /// </summary>
    [HttpGet("unread/{userId:guid}")]
    [ProducesResponseType(typeof(int), 200)]
    public async Task<ActionResult<int>> GetUnreadCount(Guid userId)
    {
        _logger.LogDebug("Getting unread count for user: {UserId}", userId);
        
        var count = await _messageService.GetUnreadCountAsync(userId);
        return Ok(count);
    }

    /// <summary>
    /// Create a new message
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(MessageDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<MessageDto>> Create([FromBody] CreateMessageRequest request)
    {
        _logger.LogInformation("Creating message for user: {UserId}", request.UserId);
        
        try
        {
            var message = await _messageService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = message.Id }, message);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing message
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(MessageDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<MessageDto>> Update(Guid id, [FromBody] UpdateMessageRequest request)
    {
        _logger.LogInformation("Updating message: {MessageId}", id);
        
        try
        {
            var message = await _messageService.UpdateAsync(id, request);
            if (message is null)
                return NotFound(new { Message = $"Message with ID {id} not found" });

            return Ok(message);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Delete a message
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting message: {MessageId}", id);
        
        var deleted = await _messageService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { Message = $"Message with ID {id} not found" });

        return NoContent();
    }
}
