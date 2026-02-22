using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using HQAudit.Application.DTOs.Auth;
using HQAudit.Infrastructure.Services;
using HQAudit.Shared.Common;
using FluentValidation;

namespace HQAudit.API.Controllers;

/// <summary>
/// Authentication controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthenticationService _authService;
    private readonly IValidator<LoginRequest> _loginValidator;
    private readonly IValidator<RefreshTokenRequest> _refreshTokenValidator;
    private readonly IValidator<ChangePasswordRequest> _changePasswordValidator;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        IAuthenticationService authService,
        IValidator<LoginRequest> loginValidator,
        IValidator<RefreshTokenRequest> refreshTokenValidator,
        IValidator<ChangePasswordRequest> changePasswordValidator,
        ILogger<AuthController> logger)
    {
        _authService = authService;
        _loginValidator = loginValidator;
        _refreshTokenValidator = refreshTokenValidator;
        _changePasswordValidator = changePasswordValidator;
        _logger = logger;
    }

    /// <summary>
    /// Login user
    /// </summary>
    /// <param name="request">Login credentials</param>
    /// <returns>Access token, refresh token, and user info</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // Validate request
        var validationResult = await _loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => new ApiError { Field = e.PropertyName, Message = e.ErrorMessage })
                .ToList();

            return BadRequest(ApiResponse<LoginResponse>.FailureResponse("Validation failed", errors));
        }

        _logger.LogInformation("Login attempt for user: {Email}", request.Email);

        var (success, response, error) = await _authService.LoginAsync(request);

        if (!success)
        {
            _logger.LogWarning("Login failed for user: {Email}, Error: {Error}", request.Email, error);
            return Unauthorized(ApiResponse<LoginResponse>.FailureResponse(error ?? "Login failed"));
        }

        _logger.LogInformation("User logged in successfully: {Email}", request.Email);

        // Set refresh token in HttpOnly cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("refreshToken", response!.RefreshToken, cookieOptions);

        return Ok(ApiResponse<LoginResponse>.SuccessResponse(response, "Login successful"));
    }

    /// <summary>
    /// Refresh access token
    /// </summary>
    /// <param name="request">Refresh token request</param>
    /// <returns>New access token</returns>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        // Get refresh token from cookie if not provided in body
        var refreshToken = string.IsNullOrEmpty(request.RefreshToken)
            ? Request.Cookies["refreshToken"]
            : request.RefreshToken;

        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(ApiResponse<LoginResponse>.FailureResponse("Refresh token not provided"));
        }

        var validationResult = await _refreshTokenValidator.ValidateAsync(new RefreshTokenRequest { RefreshToken = refreshToken });
        if (!validationResult.IsValid)
        {
            return Unauthorized(ApiResponse<LoginResponse>.FailureResponse("Invalid refresh token"));
        }

        var (success, response, error) = await _authService.RefreshTokenAsync(refreshToken);

        if (!success)
        {
            Response.Cookies.Delete("refreshToken");
            return Unauthorized(ApiResponse<LoginResponse>.FailureResponse(error ?? "Token refresh failed"));
        }

        // Update refresh token in cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTime.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("refreshToken", response!.RefreshToken, cookieOptions);

        return Ok(ApiResponse<LoginResponse>.SuccessResponse(response, "Token refreshed successfully"));
    }

    /// <summary>
    /// Logout user
    /// </summary>
    /// <returns>Success response</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(ApiResponse<object>.FailureResponse("User not authenticated"));
        }

        var refreshToken = Request.Cookies["refreshToken"];

        if (!string.IsNullOrEmpty(refreshToken))
        {
            var (success, error) = await _authService.LogoutAsync(userId, refreshToken);

            if (!success)
            {
                _logger.LogWarning("Logout failed for user: {UserId}, Error: {Error}", userId, error);
                return BadRequest(ApiResponse<object>.FailureResponse(error ?? "Logout failed"));
            }
        }

        Response.Cookies.Delete("refreshToken");

        return Ok(ApiResponse<object>.SuccessResponse(new { }, "Logout successful"));
    }

    /// <summary>
    /// Change user password
    /// </summary>
    /// <param name="request">Change password request</param>
    /// <returns>Success response</returns>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        // Validate request
        var validationResult = await _changePasswordValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .Select(e => new ApiError { Field = e.PropertyName, Message = e.ErrorMessage })
                .ToList();

            return BadRequest(ApiResponse<object>.FailureResponse("Validation failed", errors));
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized(ApiResponse<object>.FailureResponse("User not authenticated"));
        }

        var (success, error) = await _authService.ChangePasswordAsync(userId, request);

        if (!success)
        {
            return BadRequest(ApiResponse<object>.FailureResponse(error ?? "Password change failed"));
        }

        return Ok(ApiResponse<object>.SuccessResponse(new { }, "Password changed successfully"));
    }
}
