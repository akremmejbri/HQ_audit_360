using Microsoft.AspNetCore.Identity;

namespace HQAudit.Domain.Entities;

/// <summary>
/// Application user entity extending IdentityUser
/// </summary>
public class ApplicationUser : IdentityUser<Guid>
{
    /// <summary>
    /// User's first name
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// User's last name
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// User role
    /// </summary>
    public string? Role { get; set; }

    /// <summary>
    /// Associated establishment ID (for Manager role)
    /// </summary>
    public Guid? EstablishmentId { get; set; }

    /// <summary>
    /// Indicates if user is active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Last login date
    /// </summary>
    public DateTime? LastLoginDate { get; set; }

    /// <summary>
    /// Entity creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Entity modification timestamp
    /// </summary>
    public DateTime? ModifiedAt { get; set; }

    /// <summary>
    /// Soft delete flag
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Full name property (FirstName + LastName)
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// Refresh tokens for this user
    /// </summary>
    public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    /// <summary>
    /// Diagnostics created by this inspector
    /// </summary>
    public virtual ICollection<Diagnostic> CreatedDiagnostics { get; set; } = new List<Diagnostic>();

    /// <summary>
    /// Establishment managed by this user
    /// </summary>
    public virtual Establishment? ManagedEstablishment { get; set; }
}

/// <summary>
/// Refresh token entity
/// </summary>
public class RefreshToken
{
    /// <summary>
    /// Token ID
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// User ID who owns this token
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Hashed token value
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Token expiration date
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Revocation date (null if not revoked)
    /// </summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>
    /// Replacement token ID if rotated
    /// </summary>
    public Guid? ReplacedByTokenId { get; set; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Is token revoked
    /// </summary>
    public bool IsRevoked => RevokedAt.HasValue;

    /// <summary>
    /// Is token expired
    /// </summary>
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    /// <summary>
    /// Is token active (not revoked and not expired)
    /// </summary>
    public bool IsActive => !IsRevoked && !IsExpired;

    /// <summary>
    /// Reference to the user
    /// </summary>
    public virtual ApplicationUser? User { get; set; }
}
