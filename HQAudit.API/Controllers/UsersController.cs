using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HQAudit.Application.DTOs.Users;
using HQAudit.Infrastructure.Services;
using HQAudit.Shared.Common;

namespace HQAudit.API.Controllers;

/// <summary>
/// Controller for user management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new user
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> CreateUser([FromBody] CreateUserRequest request)
    {
        var user = await _userService.CreateUserAsync(request);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, 
            ApiResponse<UserResponse>.SuccessResponse(user, "User created successfully"));
    }

    /// <summary>
    /// Get user by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> GetUser(Guid id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        if (user == null)
            return NotFound(ApiResponse<UserResponse>.FailureResponse("User not found"));

        return Ok(ApiResponse<UserResponse>.SuccessResponse(user));
    }

    /// <summary>
    /// List all users with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<UserResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<UserResponse>>>> ListUsers(
        [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _userService.ListUsersAsync(pageNumber, pageSize);
        return Ok(ApiResponse<PaginatedResponse<UserResponse>>.SuccessResponse(result));
    }

    /// <summary>
    /// Update user details
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> UpdateUser(
        Guid id, [FromBody] UpdateUserRequest request)
    {
        var user = await _userService.UpdateUserAsync(id, request);
        return Ok(ApiResponse<UserResponse>.SuccessResponse(user, "User updated successfully"));
    }

    /// <summary>
    /// Activate or deactivate a user
    /// </summary>
    [HttpPatch("{id}/activate")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> ActivateUser(
        Guid id, [FromBody] ActivateUserRequest request)
    {
        var user = await _userService.ActivateUserAsync(id, request);
        return Ok(ApiResponse<UserResponse>.SuccessResponse(user, "User activation status updated"));
    }

    /// <summary>
    /// Delete a user
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<object>>> DeleteUser(Guid id)
    {
        var result = await _userService.DeleteUserAsync(id);
        if (!result)
            return NotFound(ApiResponse<object>.FailureResponse("User not found"));

        return Ok(ApiResponse<object>.SuccessResponse(null, "User deleted successfully"));
    }

    /// <summary>
    /// Assign user to establishment
    /// </summary>
    [HttpPost("{id}/assign-establishment")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<UserResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<UserResponse>>> AssignToEstablishment(
        Guid id, [FromBody] AssignEstablishmentRequest request)
    {
        var user = await _userService.AssignToEstablishmentAsync(id, request.EstablishmentId);
        return Ok(ApiResponse<UserResponse>.SuccessResponse(user, "User assigned to establishment"));
    }
}

/// <summary>
/// Request to assign user to establishment
/// </summary>
public class AssignEstablishmentRequest
{
    /// <summary>
    /// Establishment ID
    /// </summary>
    public Guid EstablishmentId { get; set; }
}
