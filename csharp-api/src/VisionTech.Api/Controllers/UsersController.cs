using Microsoft.AspNetCore.Mvc;
using VisionTech.Application.DTOs;
using VisionTech.Application.Services;
using VisionTech.Domain.Exceptions;

namespace VisionTech.Api.Controllers;

/// <summary>
/// Controller for managing users
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get a specific user by ID
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(UserDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<UserDto?>> GetById(Guid id)
    {
        _logger.LogDebug("Getting user by ID: {UserId}", id);
        
        var user = await _userService.GetByIdAsync(id);
        if (user is null)
            return NotFound(new { Message = $"User with ID {id} not found" });

        return Ok(user);
    }

    /// <summary>
    /// Get all users
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<UserDto>), 200)]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAll()
    {
        _logger.LogDebug("Getting all users");
        
        var users = await _userService.GetAllAsync();
        return Ok(users);
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserRequest request)
    {
        _logger.LogInformation("Creating user: {Username}", request.Username);
        
        try
        {
            var user = await _userService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (DomainValidationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    /// <summary>
    /// Update an existing user
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(UserDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<UserDto>> Update(Guid id, [FromBody] UpdateUserRequest request)
    {
        _logger.LogInformation("Updating user: {UserId}", id);
        
        var user = await _userService.UpdateAsync(id, request);
        if (user is null)
            return NotFound(new { Message = $"User with ID {id} not found" });

        return Ok(user);
    }

    /// <summary>
    /// Delete a user (soft delete)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        _logger.LogInformation("Deleting user: {UserId}", id);
        
        var deleted = await _userService.DeleteAsync(id);
        if (!deleted)
            return NotFound(new { Message = $"User with ID {id} not found" });

        return NoContent();
    }
}
