namespace HQAudit.Application.DTOs.Users;

/// <summary>
/// Create or update user request
/// </summary>
public class CreateUserRequest
{
    /// <summary>
    /// User email
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// First name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Temporary password (user must change on first login)
    /// </summary>
    public string TemporaryPassword { get; set; } = string.Empty;

    /// <summary>
    /// User role (Admin, Inspector, Manager)
    /// </summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// Associated establishment ID (for Manager role)
    /// </summary>
    public Guid? EstablishmentId { get; set; }
}

/// <summary>
/// Update user request
/// </summary>
public class UpdateUserRequest
{
    /// <summary>
    /// First name
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Last name
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// User role
    /// </summary>
    public string? Role { get; set; }

    /// <summary>
    /// Associated establishment ID
    /// </summary>
    public Guid? EstablishmentId { get; set; }
}

/// <summary>
/// Activate/Deactivate user request
/// </summary>
public class ActivateUserRequest
{
    /// <summary>
    /// Is user active
    /// </summary>
    public bool IsActive { get; set; }
}

/// <summary>
/// User response DTO
/// </summary>
public class UserResponse
{
    /// <summary>
    /// User ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// User email
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// First name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Full name
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// User role
    /// </summary>
    public string? Role { get; set; }

    /// <summary>
    /// Associated establishment ID
    /// </summary>
    public Guid? EstablishmentId { get; set; }

    /// <summary>
    /// Is user active
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Last login date
    /// </summary>
    public DateTime? LastLoginDate { get; set; }

    /// <summary>
    /// User creation date
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
