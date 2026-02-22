using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HQAudit.Application.DTOs.Establishments;
using HQAudit.Infrastructure.Services;
using HQAudit.Shared.Common;

namespace HQAudit.API.Controllers;

/// <summary>
/// Controller for establishment management operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EstablishmentsController : ControllerBase
{
    private readonly IEstablishmentService _establishmentService;
    private readonly ILogger<EstablishmentsController> _logger;

    public EstablishmentsController(IEstablishmentService establishmentService, ILogger<EstablishmentsController> logger)
    {
        _establishmentService = establishmentService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new establishment
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<EstablishmentResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<EstablishmentResponse>>> CreateEstablishment([FromBody] CreateEstablishmentRequest request)
    {
        var establishment = await _establishmentService.CreateEstablishmentAsync(request);
        return CreatedAtAction(nameof(GetEstablishment), new { id = establishment.Id }, 
            ApiResponse<EstablishmentResponse>.SuccessResponse(establishment, "Establishment created successfully"));
    }

    /// <summary>
    /// Get establishment by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<EstablishmentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<EstablishmentResponse>>> GetEstablishment(Guid id)
    {
        var establishment = await _establishmentService.GetEstablishmentByIdAsync(id);
        if (establishment == null)
            return NotFound(ApiResponse<EstablishmentResponse>.FailureResponse("Establishment not found"));

        return Ok(ApiResponse<EstablishmentResponse>.SuccessResponse(establishment));
    }

    /// <summary>
    /// List all establishments with pagination
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<EstablishmentResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<EstablishmentResponse>>>> ListEstablishments(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _establishmentService.ListEstablishmentsAsync(pageNumber, pageSize);
        return Ok(ApiResponse<PaginatedResponse<EstablishmentResponse>>.SuccessResponse(result));
    }

    /// <summary>
    /// List establishments managed by a specific user
    /// </summary>
    [HttpGet("manager/{managerId}")]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResponse<EstablishmentResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<EstablishmentResponse>>>> ListByManager(
        Guid managerId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _establishmentService.ListByManagerAsync(managerId, pageNumber, pageSize);
        return Ok(ApiResponse<PaginatedResponse<EstablishmentResponse>>.SuccessResponse(result));
    }

    /// <summary>
    /// Update establishment
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    [ProducesResponseType(typeof(ApiResponse<EstablishmentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<EstablishmentResponse>>> UpdateEstablishment(
        Guid id,
        [FromBody] UpdateEstablishmentRequest request)
    {
        var establishment = await _establishmentService.UpdateEstablishmentAsync(id, request);
        return Ok(ApiResponse<EstablishmentResponse>.SuccessResponse(establishment, "Establishment updated successfully"));
    }

    /// <summary>
    /// Delete establishment
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<string>>> DeleteEstablishment(Guid id)
    {
        await _establishmentService.DeleteEstablishmentAsync(id);
        return Ok(ApiResponse<string>.SuccessResponse("", "Establishment deleted successfully"));
    }

    /// <summary>
    /// Check if establishment exists
    /// </summary>
    [HttpHead("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CheckEstablishment(Guid id)
    {
        var exists = await _establishmentService.EstablishmentExistsAsync(id);
        return exists ? Ok() : NotFound();
    }

    /// <summary>
    /// Get establishment with all related diagnostics
    /// </summary>
    [HttpGet("{id}/diagnostics")]
    [ProducesResponseType(typeof(ApiResponse<EstablishmentResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<EstablishmentResponse>>> GetEstablishmentWithDiagnostics(Guid id)
    {
        var establishment = await _establishmentService.GetEstablishmentWithDiagnosticsAsync(id);
        if (establishment == null)
            return NotFound(ApiResponse<EstablishmentResponse>.FailureResponse("Establishment not found"));

        return Ok(ApiResponse<EstablishmentResponse>.SuccessResponse(establishment));
    }
}
