using HQAudit.Application.DTOs.Users;
using HQAudit.Shared.Common;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Interface for user management services
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Create a new user with temporary password
    /// </summary>
    Task<UserResponse> CreateUserAsync(CreateUserRequest request);

    /// <summary>
    /// Get user by ID
    /// </summary>
    Task<UserResponse?> GetUserByIdAsync(Guid userId);

    /// <summary>
    /// Get user by email
    /// </summary>
    Task<UserResponse?> GetUserByEmailAsync(string email);

    /// <summary>
    /// List all users with pagination
    /// </summary>
    Task<PaginatedResponse<UserResponse>> ListUsersAsync(int pageNumber = 1, int pageSize = 10);

    /// <summary>
    /// Update user details
    /// </summary>
    Task<UserResponse> UpdateUserAsync(Guid userId, UpdateUserRequest request);

    /// <summary>
    /// Toggle user active status
    /// </summary>
    Task<UserResponse> ActivateUserAsync(Guid userId, ActivateUserRequest request);

    /// <summary>
    /// Delete user (soft delete)
    /// </summary>
    Task<bool> DeleteUserAsync(Guid userId);

    /// <summary>
    /// Assign user to establishment
    /// </summary>
    Task<UserResponse> AssignToEstablishmentAsync(Guid userId, Guid establishmentId);
}
