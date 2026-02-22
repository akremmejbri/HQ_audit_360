using Microsoft.AspNetCore.Identity;
using HQAudit.Domain.Entities;
using HQAudit.Infrastructure.Data;
using HQAudit.Infrastructure.Authentication;
using HQAudit.Application.DTOs.Auth;
using Microsoft.EntityFrameworkCore;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Authentication service interface
/// </summary>
public interface IAuthenticationService
{
    /// <summary>
    /// Login user
    /// </summary>
    Task<(bool Success, LoginResponse? Response, string? Error)> LoginAsync(LoginRequest request);

    /// <summary>
    /// Refresh access token
    /// </summary>
    Task<(bool Success, LoginResponse? Response, string? Error)> RefreshTokenAsync(string refreshToken);

    /// <summary>
    /// Logout user and revoke refresh token
    /// </summary>
    Task<(bool Success, string? Error)> LogoutAsync(Guid userId, string refreshToken);

    /// <summary>
    /// Change user password
    /// </summary>
    Task<(bool Success, string? Error)> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);
}

/// <summary>
/// Authentication service implementation
/// </summary>
public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ApplicationDbContext _context;

    public AuthenticationService(
        UserManager<ApplicationUser> userManager,
        IJwtTokenService jwtTokenService,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
        _context = context;
    }

    public async Task<(bool Success, LoginResponse? Response, string? Error)> LoginAsync(LoginRequest request)
    {
        try
        {
            // Find user by email
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return (false, null, "Invalid credentials");
            }

            // Check if user is active
            if (!user.IsActive)
            {
                return (false, null, "User account is inactive");
            }

            // Verify password
            var passwordValid = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!passwordValid)
            {
                // Increment failed login attempts
                await _userManager.AccessFailedAsync(user);
                var failures = await _userManager.GetAccessFailedCountAsync(user);

                if (failures >= 5)
                {
                    await _userManager.SetLockoutEnabledAsync(user, true);
                    await _userManager.SetLockoutEndDateAsync(user, DateTime.UtcNow.AddMinutes(30));
                    return (false, null, "Account locked due to too many failed login attempts. Try again in 30 minutes.");
                }

                return (false, null, "Invalid credentials");
            }

            // Check if account is locked
            if (await _userManager.IsLockedOutAsync(user))
            {
                return (false, null, "Account is locked. Try again later.");
            }

            // Reset failed login attempts
            await _userManager.ResetAccessFailedCountAsync(user);

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);

            // Generate access token
            var accessToken = _jwtTokenService.GenerateAccessToken(user, roles);

            // Generate and store refresh token
            var refreshTokenValue = _jwtTokenService.GenerateRefreshToken();
            var refreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtTokenService.GetRefreshTokenExpirationDays())
            };

            _context.RefreshTokens.Add(refreshToken);

            // Update last login date
            user.LastLoginDate = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);

            await _context.SaveChangesAsync();

            var loginResponse = new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshTokenValue,
                ExpiresIn = _jwtTokenService.GetTokenExpirationMinutes(),
                User = MapToUserDto(user, roles)
            };

            return (true, loginResponse, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Login failed: {ex.Message}");
        }
    }

    public async Task<(bool Success, LoginResponse? Response, string? Error)> RefreshTokenAsync(string refreshTokenValue)
    {
        try
        {
            // Find the refresh token
            var refreshToken = await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == refreshTokenValue);

            if (refreshToken == null || !refreshToken.IsActive)
            {
                return (false, null, "Invalid or expired refresh token");
            }

            var user = refreshToken.User;
            if (user == null || !user.IsActive)
            {
                return (false, null, "User not found or inactive");
            }

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);

            // Generate new access token
            var newAccessToken = _jwtTokenService.GenerateAccessToken(user, roles);

            // Generate new refresh token (rotation)
            var newRefreshTokenValue = _jwtTokenService.GenerateRefreshToken();
            var newRefreshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshTokenValue,
                ExpiresAt = DateTime.UtcNow.AddDays(_jwtTokenService.GetRefreshTokenExpirationDays())
            };

            // Revoke old refresh token
            refreshToken.RevokedAt = DateTime.UtcNow;
            refreshToken.ReplacedByTokenId = newRefreshToken.Id;

            _context.RefreshTokens.Update(refreshToken);
            _context.RefreshTokens.Add(newRefreshToken);
            await _context.SaveChangesAsync();

            var loginResponse = new LoginResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshTokenValue,
                ExpiresIn = _jwtTokenService.GetTokenExpirationMinutes(),
                User = MapToUserDto(user, roles)
            };

            return (true, loginResponse, null);
        }
        catch (Exception ex)
        {
            return (false, null, $"Token refresh failed: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> LogoutAsync(Guid userId, string refreshTokenValue)
    {
        try
        {
            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.UserId == userId && rt.Token == refreshTokenValue);

            if (refreshToken != null && !refreshToken.IsRevoked)
            {
                refreshToken.RevokedAt = DateTime.UtcNow;
                _context.RefreshTokens.Update(refreshToken);
                await _context.SaveChangesAsync();
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Logout failed: {ex.Message}");
        }
    }

    public async Task<(bool Success, string? Error)> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
            {
                return (false, "User not found");
            }

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return (false, $"Password change failed: {errors}");
            }

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"Password change failed: {ex.Message}");
        }
    }

    private UserDto MapToUserDto(ApplicationUser user, IList<string> roles)
    {
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = roles.FirstOrDefault(),
            EstablishmentId = user.EstablishmentId,
            IsActive = user.IsActive,
            LastLoginDate = user.LastLoginDate
        };
    }
}
