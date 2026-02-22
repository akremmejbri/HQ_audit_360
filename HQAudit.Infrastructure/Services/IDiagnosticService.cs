using HQAudit.Application.DTOs.Diagnostics;
using HQAudit.Shared.Common;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Interface for diagnostic management and scoring services
/// </summary>
public interface IDiagnosticService
{
    /// <summary>
    /// Create a new diagnostic for an establishment
    /// </summary>
    Task<DiagnosticResponse> CreateDiagnosticAsync(CreateDiagnosticRequest request);

    /// <summary>
    /// Get diagnostic by ID with all items
    /// </summary>
    Task<DiagnosticResponse?> GetDiagnosticByIdAsync(Guid diagnosticId);

    /// <summary>
    /// List diagnostics for an establishment
    /// </summary>
    Task<PaginatedResponse<DiagnosticResponse>> ListByEstablishmentAsync(Guid establishmentId, int pageNumber = 1, int pageSize = 10);

    /// <summary>
    /// List all diagnostics with pagination
    /// </summary>
    Task<PaginatedResponse<DiagnosticResponse>> ListAllAsync(int pageNumber = 1, int pageSize = 10);

    /// <summary>
    /// Add item to diagnostic
    /// </summary>
    Task<DiagnosticItemResponse> AddItemAsync(Guid diagnosticId, AddDiagnosticItemRequest request);

    /// <summary>
    /// Update diagnostic item score and comment
    /// </summary>
    Task<DiagnosticItemResponse> UpdateItemAsync(Guid diagnosticId, Guid itemId, UpdateDiagnosticItemRequest request);

    /// <summary>
    /// Remove item from diagnostic
    /// </summary>
    Task<bool> RemoveItemAsync(Guid diagnosticId, Guid itemId);

    /// <summary>
    /// Submit diagnostic (calculate final score and create alerts)
    /// </summary>
    Task<DiagnosticResponse> SubmitDiagnosticAsync(Guid diagnosticId, SubmitDiagnosticRequest request);

    /// <summary>
    /// Calculate final score for a diagnostic
    /// </summary>
    Task<decimal> CalculateFinalScoreAsync(Guid diagnosticId);

    /// <summary>
    /// Get diagnostic statistics for an establishment
    /// </summary>
    Task<dynamic?> GetDiagnosticStatsAsync(Guid establishmentId);

    /// <summary>
    /// Generate PDF report for a diagnostic
    /// </summary>
    Task<byte[]> GenerateReportAsync(Guid diagnosticId);
}
