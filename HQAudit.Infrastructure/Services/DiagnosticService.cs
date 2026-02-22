using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using HQAudit.Application.DTOs.Diagnostics;
using HQAudit.Domain.Entities;
using HQAudit.Domain.Enums;
using HQAudit.Infrastructure.Data;
using HQAudit.Shared.Common;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Service for managing diagnostics
/// </summary>
public class DiagnosticService : IDiagnosticService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DiagnosticService> _logger;

    public DiagnosticService(ApplicationDbContext context, ILogger<DiagnosticService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DiagnosticResponse> CreateDiagnosticAsync(CreateDiagnosticRequest request)
    {
        try
        {
            var diagnostic = new Diagnostic
            {
                Id = Guid.NewGuid(),
                EstablishmentId = request.EstablishmentId,
                InspectorId = Guid.Empty,
                DiagnosticDate = request.DiagnosticDate,
                Notes = request.Notes,
                Status = DiagnosticStatus.Draft,
                CreatedAt = DateTime.UtcNow
            };

            _context.Diagnostics.Add(diagnostic);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Diagnostic created: {diagnostic.Id}");
            return MapToResponse(diagnostic);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating diagnostic: {ex.Message}");
            throw;
        }
    }

    public async Task<DiagnosticResponse?> GetDiagnosticByIdAsync(Guid diagnosticId)
    {
        var diagnostic = await _context.Diagnostics
            .Include(d => d.Establishment)
            .Include(d => d.Inspector)
            .Include(d => d.Items)
            .FirstOrDefaultAsync(d => d.Id == diagnosticId && !d.IsDeleted);

        return diagnostic != null ? MapToResponse(diagnostic) : null;
    }

    public async Task<PaginatedResponse<DiagnosticResponse>> ListAllAsync(int pageNumber = 1, int pageSize = 10)
    {
        try
        {
            var query = _context.Diagnostics
                .Include(d => d.Establishment)
                .Include(d => d.Inspector)
                .Where(d => !d.IsDeleted);

            var total = await query.CountAsync();
            var diagnostics = await query
                .OrderByDescending(d => d.DiagnosticDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PaginatedResponse<DiagnosticResponse>.Create(
                diagnostics.Select(MapToResponse).ToList(),
                pageNumber,
                pageSize,
                total
            );
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error listing diagnostics: {ex.Message}");
            throw;
        }
    }

    public async Task<PaginatedResponse<DiagnosticResponse>> ListByEstablishmentAsync(
        Guid establishmentId, int pageNumber = 1, int pageSize = 10)
    {
        try
        {
            var query = _context.Diagnostics
                .Include(d => d.Establishment)
                .Include(d => d.Inspector)
                .Where(d => d.EstablishmentId == establishmentId && !d.IsDeleted);

            var total = await query.CountAsync();
            var diagnostics = await query
                .OrderByDescending(d => d.DiagnosticDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PaginatedResponse<DiagnosticResponse>.Create(
                diagnostics.Select(MapToResponse).ToList(),
                pageNumber,
                pageSize,
                total
            );
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error listing diagnostics by establishment: {ex.Message}");
            throw;
        }
    }

    public async Task<DiagnosticItemResponse> AddItemAsync(Guid diagnosticId, AddDiagnosticItemRequest request)
    {
        try
        {
            var diagnostic = await _context.Diagnostics
                .FirstOrDefaultAsync(d => d.Id == diagnosticId && !d.IsDeleted);

            if (diagnostic == null)
                throw new KeyNotFoundException($"Diagnostic {diagnosticId} not found");

            var item = new DiagnosticItem
            {
                Id = Guid.NewGuid(),
                DiagnosticId = diagnosticId,
                CriterionId = request.CriterionId,
                Score = request.Score,
                Comment = request.Comment,
                CreatedAt = DateTime.UtcNow
            };

            _context.DiagnosticItems.Add(item);
            await _context.SaveChangesAsync();

            return MapItemToResponse(item);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error adding diagnostic item: {ex.Message}");
            throw;
        }
    }

    public async Task<DiagnosticItemResponse> UpdateItemAsync(
        Guid diagnosticId, Guid itemId, UpdateDiagnosticItemRequest request)
    {
        try
        {
            var item = await _context.DiagnosticItems
                .FirstOrDefaultAsync(i => i.Id == itemId && i.DiagnosticId == diagnosticId && !i.IsDeleted);

            if (item == null)
                throw new KeyNotFoundException($"Diagnostic item {itemId} not found");

            if (request.Score.HasValue)
                item.Score = request.Score.Value;
            if (!string.IsNullOrEmpty(request.Comment))
                item.Comment = request.Comment;

            item.ModifiedAt = DateTime.UtcNow;
            _context.DiagnosticItems.Update(item);
            await _context.SaveChangesAsync();

            return MapItemToResponse(item);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating diagnostic item: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> RemoveItemAsync(Guid diagnosticId, Guid itemId)
    {
        try
        {
            var item = await _context.DiagnosticItems
                .FirstOrDefaultAsync(i => i.Id == itemId && i.DiagnosticId == diagnosticId && !i.IsDeleted);

            if (item == null)
                throw new KeyNotFoundException($"Diagnostic item {itemId} not found");

            item.IsDeleted = true;
            item.ModifiedAt = DateTime.UtcNow;
            _context.DiagnosticItems.Update(item);
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error removing diagnostic item: {ex.Message}");
            throw;
        }
    }

    public async Task<DiagnosticResponse> SubmitDiagnosticAsync(Guid diagnosticId, SubmitDiagnosticRequest request)
    {
        try
        {
            var diagnostic = await _context.Diagnostics
                .Include(d => d.Establishment)
                .Include(d => d.Inspector)
                .Include(d => d.Items)
                .FirstOrDefaultAsync(d => d.Id == diagnosticId && !d.IsDeleted);

            if (diagnostic == null)
                throw new KeyNotFoundException($"Diagnostic {diagnosticId} not found");

            diagnostic.Status = DiagnosticStatus.Submitted;
            diagnostic.NextAuditDate = request.NextAuditDate;
            if (!string.IsNullOrEmpty(request.Notes))
                diagnostic.Notes = request.Notes;
            diagnostic.ModifiedAt = DateTime.UtcNow;

            // Calculate final score
            if (diagnostic.Items.Any())
            {
                diagnostic.CalculateFinalScore();
            }

            _context.Diagnostics.Update(diagnostic);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Diagnostic submitted: {diagnosticId}");
            return MapToResponse(diagnostic);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error submitting diagnostic: {ex.Message}");
            throw;
        }
    }

    public async Task<decimal> CalculateFinalScoreAsync(Guid diagnosticId)
    {
        try
        {
            var diagnostic = await _context.Diagnostics
                .Include(d => d.Items)
                .FirstOrDefaultAsync(d => d.Id == diagnosticId && !d.IsDeleted);

            if (diagnostic == null)
                throw new KeyNotFoundException($"Diagnostic {diagnosticId} not found");

            if (!diagnostic.Items.Any())
                return 0;

            diagnostic.CalculateFinalScore();
            _context.Diagnostics.Update(diagnostic);
            await _context.SaveChangesAsync();

            return diagnostic.FinalScore ?? 0;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error calculating final score: {ex.Message}");
            throw;
        }
    }

    public async Task<dynamic?> GetDiagnosticStatsAsync(Guid establishmentId)
    {
        try
        {
            var diagnostics = await _context.Diagnostics
                .Where(d => d.EstablishmentId == establishmentId && !d.IsDeleted)
                .OrderByDescending(d => d.DiagnosticDate)
                .ToListAsync();

            if (!diagnostics.Any())
                return null;

            var totalDiagnostics = diagnostics.Count;
            var completedCount = diagnostics.Count(d => d.Status == DiagnosticStatus.Completed);
            var averageScore = diagnostics.Where(d => d.FinalScore.HasValue)
                .Average(d => d.FinalScore.Value);

            return new
            {
                TotalDiagnostics = totalDiagnostics,
                CompletedCount = completedCount,
                AverageScore = Math.Round(averageScore, 2),
                LastDiagnosticDate = diagnostics.First().DiagnosticDate,
                LastScore = diagnostics.First().FinalScore
            };
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error getting diagnostic stats: {ex.Message}");
            throw;
        }
    }

    public async Task<byte[]> GenerateReportAsync(Guid diagnosticId)
    {
        try
        {
            var diagnostic = await _context.Diagnostics
                .Include(d => d.Establishment)
                .Include(d => d.Inspector)
                .Include(d => d.Items)
                .FirstOrDefaultAsync(d => d.Id == diagnosticId && !d.IsDeleted);

            if (diagnostic == null)
                throw new KeyNotFoundException($"Diagnostic {diagnosticId} not found");

            // TODO: Implement PDF generation using a library like iTextSharp or SelectPdf
            // For now, return empty byte array
            return Array.Empty<byte>();
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error generating report: {ex.Message}");
            throw;
        }
    }

    private DiagnosticResponse MapToResponse(Diagnostic diagnostic)
    {
        return new DiagnosticResponse
        {
            Id = diagnostic.Id,
            EstablishmentId = diagnostic.EstablishmentId,
            EstablishmentName = diagnostic.Establishment?.Name,
            InspectorId = diagnostic.InspectorId,
            InspectorName = diagnostic.Inspector != null
                ? $"{diagnostic.Inspector.FirstName} {diagnostic.Inspector.LastName}"
                : null,
            DiagnosticDate = diagnostic.DiagnosticDate,
            FinalScore = diagnostic.FinalScore,
            Status = diagnostic.Status,
            Notes = diagnostic.Notes,
            NextAuditDate = diagnostic.NextAuditDate,
            Items = diagnostic.Items?.Select(MapItemToResponse).ToList() ?? new(),
            CreatedAt = diagnostic.CreatedAt,
            ModifiedAt = diagnostic.ModifiedAt
        };
    }

    private DiagnosticItemResponse MapItemToResponse(DiagnosticItem item)
    {
        return new DiagnosticItemResponse
        {
            Id = item.Id,
            CriterionId = item.CriterionId,
            Score = item.Score,
            Comment = item.Comment,
            IsCompliant = item.Score >= 70
        };
    }
}

