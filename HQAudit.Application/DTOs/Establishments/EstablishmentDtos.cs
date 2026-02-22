using HQAudit.Domain.Enums;

namespace HQAudit.Application.DTOs.Establishments;

/// <summary>
/// Create or update establishment request
/// </summary>
public class CreateEstablishmentRequest
{
    /// <summary>
    /// Establishment name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Street address
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// City
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Postal code
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// Country
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Establishment type
    /// </summary>
    public EstablishmentType Type { get; set; }

    /// <summary>
    /// Contact phone
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Contact email
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Manager user ID
    /// </summary>
    public Guid? ManagerId { get; set; }

    /// <summary>
    /// License number
    /// </summary>
    public string? LicenseNumber { get; set; }
}

/// <summary>
/// Update establishment request
/// </summary>
public class UpdateEstablishmentRequest
{
    /// <summary>
    /// Establishment name
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// Street address
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// City
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Postal code
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// Country
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Establishment type
    /// </summary>
    public EstablishmentType? Type { get; set; }

    /// <summary>
    /// Contact phone
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Contact email
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Manager user ID
    /// </summary>
    public Guid? ManagerId { get; set; }

    /// <summary>
    /// License number
    /// </summary>
    public string? LicenseNumber { get; set; }
}

/// <summary>
/// Establishment response DTO
/// </summary>
public class EstablishmentResponse
{
    /// <summary>
    /// Establishment ID
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Establishment name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Street address
    /// </summary>
    public string? Street { get; set; }

    /// <summary>
    /// City
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Postal code
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// Country
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Establishment type
    /// </summary>
    public EstablishmentType Type { get; set; }

    /// <summary>
    /// Contact phone
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Contact email
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Manager ID
    /// </summary>
    public Guid? ManagerId { get; set; }

    /// <summary>
    /// Manager name
    /// </summary>
    public string? ManagerName { get; set; }

    /// <summary>
    /// License number
    /// </summary>
    public string? LicenseNumber { get; set; }

    /// <summary>
    /// Creation date
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Last diagnostic date
    /// </summary>
    public DateTime? LastDiagnosticDate { get; set; }

    /// <summary>
    /// Last diagnostic score
    /// </summary>
    public decimal? LastDiagnosticScore { get; set; }
}
