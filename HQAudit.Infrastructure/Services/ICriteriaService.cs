using HQAudit.Application.DTOs.Criteria;
using HQAudit.Shared.Common;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Interface for criterion and category management services
/// </summary>
public interface ICriteriaService
{
    /// <summary>
    /// Get all criterion categories with pagination
    /// </summary>
    Task<PaginatedResponse<CriterionCategoryResponse>> GetCategoriesAsync(int pageNumber = 1, int pageSize = 10);

    /// <summary>
    /// Get all criteria with optional category filter
    /// </summary>
    Task<PaginatedResponse<CriterionResponse>> GetCriteriaAsync(Guid? categoryId = null, int pageNumber = 1, int pageSize = 20);

    /// <summary>
    /// Get criterion by ID
    /// </summary>
    Task<CriterionResponse?> GetCriterionByIdAsync(Guid criterionId);

    /// <summary>
    /// Get criterion by code
    /// </summary>
    Task<CriterionResponse?> GetCriterionByCodeAsync(string code);

    /// <summary>
    /// Create new criterion
    /// </summary>
    Task<CriterionResponse> CreateCriterionAsync(CreateCriterionRequest request);

    /// <summary>
    /// Update criterion
    /// </summary>
    Task<CriterionResponse> UpdateCriterionAsync(Guid criterionId, UpdateCriterionRequest request);

    /// <summary>
    /// Delete criterion (soft delete)
    /// </summary>
    Task<bool> DeleteCriterionAsync(Guid criterionId);

    /// <summary>
    /// Check if criterion code is unique
    /// </summary>
    Task<bool> IsCriterionCodeUniqueAsync(string code, Guid? excludeId = null);

    /// <summary>
    /// Get category by ID
    /// </summary>
    Task<CriterionCategoryResponse?> GetCategoryByIdAsync(Guid categoryId);

    /// <summary>
    /// Get all criteria for a category
    /// </summary>
    Task<List<CriterionResponse>> GetCriteriaByCategotyAsync(Guid categoryId);
}
