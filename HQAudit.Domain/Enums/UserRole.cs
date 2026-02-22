namespace HQAudit.Domain.Enums;

/// <summary>
/// User roles in the system
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Administrator role with full system access
    /// </summary>
    Admin,

    /// <summary>
    /// Inspector role for creating and completing diagnostics
    /// </summary>
    Inspector,

    /// <summary>
    /// Manager role for viewing diagnostics and managing establishment
    /// </summary>
    Manager
}
