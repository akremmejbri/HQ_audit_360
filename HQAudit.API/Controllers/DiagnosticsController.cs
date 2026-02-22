using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using HQAudit.Application.DTOs.Diagnostics;
using HQAudit.Infrastructure.Services;
using HQAudit.Shared.Common;

namespace HQAudit.API.Controllers;

/// <summary>
/// Controller for diagnostic management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DiagnosticsController : ControllerBase
{
    private readonly IDiagnosticService _diagnosticService;
    private readonly ILogger<DiagnosticsController> _logger;

    public DiagnosticsController(IDiagnosticService diagnosticService, ILogger<DiagnosticsController> logger)
    {
        _diagnosticService = diagnosticService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new diagnostic
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Inspector")]
    [ProducesResponseType(typeof(ApiResponse<DiagnosticResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<DiagnosticResponse>>> CreateDiagnostic(
        [FromBody] CreateDiagnosticRequest request)
    {
        var diagnostic = await _diagnosticService.CreateDiagnosticAsync(request);
        return CreatedAtAction(nameof(GetDiagnostic), new { id = diagnostic.Id },
            ApiResponse<DiagnosticResponse>.SuccessResponse(diagnostic, "Diagnostic created successfully"));
    }

    /// <summary>
    /// Get diagnostic by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<DiagnosticResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<DiagnosticResponse>>> GetDiagnostic(Guid id)
    {
        var diagnostic = await _diagnosticService.GetDiagnosticByIdAsync(id);
        if (diagnostic == null)
            return NotFound(ApiResponse<DiagnosticResponse>.FailureResponse("Diagnostic not found"));

        return Ok(ApiResponse<DiagnosticResponse>.SuccessResponse(diagnostic));
    }

    /// <summary>
    /// List all diagnostics with pagination
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<DiagnosticResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<DiagnosticResponse>>>> ListDiagnostics(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _diagnosticService.ListAllAsync(pageNumber, pageSize);
        return Ok(ApiResponse<PaginatedResponse<DiagnosticResponse>>.SuccessResponse(result));
    }

    /// <summary>
    /// List diagnostics for a specific establishment
    /// </summary>
    [HttpGet("establishment/{establishmentId}")]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<DiagnosticResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<DiagnosticResponse>>>> ListByEstablishment(
        Guid establishmentId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _diagnosticService.ListByEstablishmentAsync(establishmentId, pageNumber, pageSize);
        return Ok(ApiResponse<PaginatedResponse<DiagnosticResponse>>.SuccessResponse(result));
    }

    /// <summary>
    /// Add item to diagnostic
    /// </summary>
    [HttpPost("{id}/items")]
    [Authorize(Roles = "Admin,Inspector")]
    [ProducesResponseType(typeof(ApiResponse<DiagnosticItemResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<DiagnosticItemResponse>>> AddDiagnosticItem(
        Guid id,
        [FromBody] AddDiagnosticItemRequest request)
    {
        var item = await _diagnosticService.AddItemAsync(id, request);
        return CreatedAtAction(nameof(GetDiagnostic), new { id = id },
            ApiResponse<DiagnosticItemResponse>.SuccessResponse(item, "Item added successfully"));
    }

    /// <summary>
    /// Update diagnostic item
    /// </summary>
    [HttpPut("{id}/items/{itemId}")]
    [Authorize(Roles = "Admin,Inspector")]
    [ProducesResponseType(typeof(ApiResponse<DiagnosticItemResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<DiagnosticItemResponse>>> UpdateDiagnosticItem(
        Guid id,
        Guid itemId,
        [FromBody] UpdateDiagnosticItemRequest request)
    {
        var item = await _diagnosticService.UpdateItemAsync(id, itemId, request);
        return Ok(ApiResponse<DiagnosticItemResponse>.SuccessResponse(item, "Item updated successfully"));
    }

    /// <summary>
    /// Remove item from diagnostic
    /// </summary>
    [HttpDelete("{id}/items/{itemId}")]
    [Authorize(Roles = "Admin,Inspector")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<string>>> RemoveDiagnosticItem(Guid id, Guid itemId)
    {
        await _diagnosticService.RemoveItemAsync(id, itemId);
        return Ok(ApiResponse<string>.SuccessResponse("", "Item removed successfully"));
    }

    /// <summary>
    /// Submit diagnostic for approval
    /// </summary>
    [HttpPost("{id}/submit")]
    [Authorize(Roles = "Admin,Inspector")]
    [ProducesResponseType(typeof(ApiResponse<DiagnosticResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<DiagnosticResponse>>> SubmitDiagnostic(
        Guid id,
        [FromBody] SubmitDiagnosticRequest request)
    {
        var diagnostic = await _diagnosticService.SubmitDiagnosticAsync(id, request);
        return Ok(ApiResponse<DiagnosticResponse>.SuccessResponse(diagnostic, "Diagnostic submitted successfully"));
    }

    /// <summary>
    /// Calculate final score for a diagnostic
    /// </summary>
    [HttpPost("{id}/calculate-score")]
    [ProducesResponseType(typeof(ApiResponse<decimal>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<decimal>>> CalculateFinalScore(Guid id)
    {
        var score = await _diagnosticService.CalculateFinalScoreAsync(id);
        return Ok(ApiResponse<decimal>.SuccessResponse(score, "Score calculated successfully"));
    }

    /// <summary>
    /// Get diagnostic statistics
    /// </summary>
    [HttpGet("{id}/stats")]
    [ProducesResponseType(typeof(ApiResponse<dynamic>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<dynamic>>> GetDiagnosticStats(Guid id)
    {
        var stats = await _diagnosticService.GetDiagnosticStatsAsync(id);
        if (stats == null)
            return NotFound(ApiResponse<dynamic>.FailureResponse("No statistics available"));

        return Ok(ApiResponse<dynamic>.SuccessResponse(stats));
    }

    /// <summary>
    /// Generate PDF report for a diagnostic
    /// </summary>
    [HttpGet("{id}/report")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> GenerateReport(Guid id)
    {
        var report = await _diagnosticService.GenerateReportAsync(id);
        return File(report, "application/pdf", $"diagnostic_{id}.pdf");
    }
}
