using HQAudit.Domain.Common;
using HQAudit.Domain.Enums;
using HQAudit.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;

namespace HQAudit.Domain.Entities;

/// <summary>
/// Establishment entity representing a food service establishment
/// </summary>
public class Establishment : BaseEntity
{
    /// <summary>
    /// Establishment name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Establishment address (stored as JSONB in PostgreSQL)
    /// </summary>
    [NotMapped]
    public Address? Address { get; set; }

    /// <summary>
    /// Establishment type
    /// </summary>
    public EstablishmentType Type { get; set; }

    /// <summary>
    /// Contact phone number
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Contact email
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Manager ID (FK to ApplicationUser)
    /// </summary>
    public Guid? ManagerId { get; set; }

    /// <summary>
    /// Business license number
    /// </summary>
    public string? LicenseNumber { get; set; }

    /// <summary>
    /// Reference to the manager user
    /// </summary>
    public virtual ApplicationUser? Manager { get; set; }

    /// <summary>
    /// Collection of diagnostics for this establishment
    /// </summary>
    public virtual ICollection<Diagnostic> Diagnostics { get; set; } = new List<Diagnostic>();
}
