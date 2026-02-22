using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using HQAudit.Application.DTOs.Users;
using HQAudit.Domain.Entities;
using HQAudit.Infrastructure.Data;
using HQAudit.Shared.Common;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Service for managing users
/// </summary>
public class UserService : IUserService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            Role = request.Role ?? "Inspector",
            EstablishmentId = request.EstablishmentId
        };

        var result = await _userManager.CreateAsync(user, request.TemporaryPassword);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException($"Failed to create user: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }

        if (!string.IsNullOrEmpty(request.Role))
        {
            await _userManager.AddToRoleAsync(user, request.Role);
        }

        return MapToResponse(user);
    }

    public async Task<UserResponse?> GetUserByIdAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user != null && !user.IsDeleted ? MapToResponse(user) : null;
    }

    public async Task<UserResponse?> GetUserByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user != null && !user.IsDeleted ? MapToResponse(user) : null;
    }

    public async Task<PaginatedResponse<UserResponse>> ListUsersAsync(int pageNumber = 1, int pageSize = 10)
    {
        var query = _userManager.Users.Where(u => !u.IsDeleted);
        
        var total = await query.CountAsync();
        var users = await query
            .OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return PaginatedResponse<UserResponse>.Create(
            users.Select(MapToResponse).ToList(),
            pageNumber,
            pageSize,
            total
        );
    }

    public async Task<UserResponse> UpdateUserAsync(Guid userId, UpdateUserRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null || user.IsDeleted)
            throw new KeyNotFoundException($"User {userId} not found");

        if (!string.IsNullOrEmpty(request.FirstName))
            user.FirstName = request.FirstName;
        
        if (!string.IsNullOrEmpty(request.LastName))
            user.LastName = request.LastName;
        
        if (!string.IsNullOrEmpty(request.Role))
            user.Role = request.Role;
        
        if (request.EstablishmentId.HasValue)
            user.EstablishmentId = request.EstablishmentId;

        user.ModifiedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException($"Failed to update user: {string.Join(", ", result.Errors.Select(e => e.Description))}");

        return MapToResponse(user);
    }

    public async Task<UserResponse> ActivateUserAsync(Guid userId, ActivateUserRequest request)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null || user.IsDeleted)
            throw new KeyNotFoundException($"User {userId} not found");

        user.IsActive = request.IsActive;
        user.ModifiedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException($"Failed to update user status");

        return MapToResponse(user);
    }

    public async Task<bool> DeleteUserAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return false;

        user.IsDeleted = true;
        user.ModifiedAt = DateTime.UtcNow;
        
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    public async Task<UserResponse> AssignToEstablishmentAsync(Guid userId, Guid establishmentId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null || user.IsDeleted)
            throw new KeyNotFoundException($"User {userId} not found");

        var establishment = await _context.Establishments.FindAsync(establishmentId);
        if (establishment == null || establishment.IsDeleted)
            throw new KeyNotFoundException($"Establishment {establishmentId} not found");

        user.EstablishmentId = establishmentId;
        user.ModifiedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            throw new InvalidOperationException($"Failed to assign user to establishment");

        return MapToResponse(user);
    }

    private static UserResponse MapToResponse(ApplicationUser user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? "",
            Role = user.Role ?? "Inspector",
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginDate = user.LastLoginDate
        };
    }
}
