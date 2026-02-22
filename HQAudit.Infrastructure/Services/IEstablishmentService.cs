using HQAudit.Application.DTOs.Establishments;
using HQAudit.Shared.Common;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Interface for establishment management services
/// </summary>
public interface IEstablishmentService
{
    /// <summary>
    /// Create a new establishment
    /// </summary>
    Task<EstablishmentResponse> CreateEstablishmentAsync(CreateEstablishmentRequest request);

    /// <summary>
    /// Get establishment by ID
    /// </summary>
    Task<EstablishmentResponse?> GetEstablishmentByIdAsync(Guid establishmentId);

    /// <summary>
    /// List all establishments with pagination
    /// </summary>
    Task<PaginatedResponse<EstablishmentResponse>> ListEstablishmentsAsync(int pageNumber = 1, int pageSize = 10);

    /// <summary>
    /// List establishments managed by a specific user
    /// </summary>
    Task<PaginatedResponse<EstablishmentResponse>> ListByManagerAsync(Guid managerId, int pageNumber = 1, int pageSize = 10);

    /// <summary>
    /// Update establishment details
    /// </summary>
    Task<EstablishmentResponse> UpdateEstablishmentAsync(Guid establishmentId, UpdateEstablishmentRequest request);

    /// <summary>
    /// Delete establishment (soft delete)
    /// </summary>
    Task<bool> DeleteEstablishmentAsync(Guid establishmentId);

    /// <summary>
    /// Check if establishment exists
    /// </summary>
    Task<bool> EstablishmentExistsAsync(Guid establishmentId);

    /// <summary>
    /// Get establishment with all related diagnostics
    /// </summary>
    Task<EstablishmentResponse?> GetEstablishmentWithDiagnosticsAsync(Guid establishmentId);
}
