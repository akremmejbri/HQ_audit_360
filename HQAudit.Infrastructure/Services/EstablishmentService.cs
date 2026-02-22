using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using HQAudit.Application.DTOs.Establishments;
using HQAudit.Domain.Entities;
using HQAudit.Domain.ValueObjects;
using HQAudit.Infrastructure.Data;
using HQAudit.Shared.Common;

namespace HQAudit.Infrastructure.Services;

/// <summary>
/// Service for managing establishments
/// </summary>
public class EstablishmentService : IEstablishmentService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<EstablishmentService> _logger;

    public EstablishmentService(ApplicationDbContext context, ILogger<EstablishmentService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<EstablishmentResponse> CreateEstablishmentAsync(CreateEstablishmentRequest request)
    {
        try
        {
            var establishment = new Establishment
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Type = request.Type,
                Phone = request.Phone,
                Email = request.Email,
                ManagerId = request.ManagerId,
                LicenseNumber = request.LicenseNumber,
                CreatedAt = DateTime.UtcNow,
                Address = new Address
                {
                    Street = request.Street,
                    City = request.City,
                    PostalCode = request.PostalCode,
                    Country = request.Country
                }
            };

            _context.Establishments.Add(establishment);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Establishment created: {establishment.Id}");
            return MapToResponse(establishment);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error creating establishment: {ex.Message}");
            throw;
        }
    }

    public async Task<EstablishmentResponse?> GetEstablishmentByIdAsync(Guid establishmentId)
    {
        var establishment = await _context.Establishments
            .Include(e => e.Manager)
            .FirstOrDefaultAsync(e => e.Id == establishmentId && !e.IsDeleted);

        return establishment != null ? MapToResponse(establishment) : null;
    }

    public async Task<PaginatedResponse<EstablishmentResponse>> ListEstablishmentsAsync(int pageNumber = 1, int pageSize = 10)
    {
        try
        {
            var query = _context.Establishments
                .Include(e => e.Manager)
                .Where(e => !e.IsDeleted);

            var total = await query.CountAsync();
            var establishments = await query
                .OrderBy(e => e.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PaginatedResponse<EstablishmentResponse>.Create(
                establishments.Select(MapToResponse).ToList(),
                pageNumber,
                pageSize,
                total
            );
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error listing establishments: {ex.Message}");
            throw;
        }
    }

    public async Task<PaginatedResponse<EstablishmentResponse>> ListByManagerAsync(Guid managerId, int pageNumber = 1, int pageSize = 10)
    {
        try
        {
            var query = _context.Establishments
                .Include(e => e.Manager)
                .Where(e => e.ManagerId == managerId && !e.IsDeleted);

            var total = await query.CountAsync();
            var establishments = await query
                .OrderBy(e => e.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return PaginatedResponse<EstablishmentResponse>.Create(
                establishments.Select(MapToResponse).ToList(),
                pageNumber,
                pageSize,
                total
            );
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error listing establishments by manager: {ex.Message}");
            throw;
        }
    }

    public async Task<EstablishmentResponse> UpdateEstablishmentAsync(Guid establishmentId, UpdateEstablishmentRequest request)
    {
        try
        {
            var establishment = await _context.Establishments
                .Include(e => e.Manager)
                .FirstOrDefaultAsync(e => e.Id == establishmentId && !e.IsDeleted);

            if (establishment == null)
                throw new KeyNotFoundException($"Establishment {establishmentId} not found");

            if (!string.IsNullOrEmpty(request.Name))
                establishment.Name = request.Name;

            if (request.Type.HasValue)
                establishment.Type = request.Type.Value;

            if (!string.IsNullOrEmpty(request.Phone))
                establishment.Phone = request.Phone;

            if (!string.IsNullOrEmpty(request.Email))
                establishment.Email = request.Email;

            if (request.ManagerId.HasValue)
                establishment.ManagerId = request.ManagerId.Value;

            if (!string.IsNullOrEmpty(request.LicenseNumber))
                establishment.LicenseNumber = request.LicenseNumber;

            if (request.Street != null || request.City != null || request.PostalCode != null || request.Country != null)
            {
                if (establishment.Address == null)
                    establishment.Address = new Address();

                if (!string.IsNullOrEmpty(request.Street))
                    establishment.Address.Street = request.Street;
                if (!string.IsNullOrEmpty(request.City))
                    establishment.Address.City = request.City;
                if (!string.IsNullOrEmpty(request.PostalCode))
                    establishment.Address.PostalCode = request.PostalCode;
                if (!string.IsNullOrEmpty(request.Country))
                    establishment.Address.Country = request.Country;
            }

            establishment.ModifiedAt = DateTime.UtcNow;
            _context.Establishments.Update(establishment);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Establishment updated: {establishmentId}");
            return MapToResponse(establishment);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error updating establishment: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> DeleteEstablishmentAsync(Guid establishmentId)
    {
        try
        {
            var establishment = await _context.Establishments
                .FirstOrDefaultAsync(e => e.Id == establishmentId && !e.IsDeleted);

            if (establishment == null)
                throw new KeyNotFoundException($"Establishment {establishmentId} not found");

            establishment.IsDeleted = true;
            establishment.ModifiedAt = DateTime.UtcNow;
            _context.Establishments.Update(establishment);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Establishment deleted: {establishmentId}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deleting establishment: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> EstablishmentExistsAsync(Guid establishmentId)
    {
        return await _context.Establishments
            .AnyAsync(e => e.Id == establishmentId && !e.IsDeleted);
    }

    public async Task<EstablishmentResponse?> GetEstablishmentWithDiagnosticsAsync(Guid establishmentId)
    {
        var establishment = await _context.Establishments
            .Include(e => e.Manager)
            .Include(e => e.Diagnostics)
            .FirstOrDefaultAsync(e => e.Id == establishmentId && !e.IsDeleted);

        return establishment != null ? MapToResponse(establishment) : null;
    }

    private EstablishmentResponse MapToResponse(Establishment establishment)
    {
        var lastDiagnostic = establishment.Diagnostics?
            .OrderByDescending(d => d.DiagnosticDate)
            .FirstOrDefault();

        return new EstablishmentResponse
        {
            Id = establishment.Id,
            Name = establishment.Name,
            Street = establishment.Address?.Street,
            City = establishment.Address?.City,
            PostalCode = establishment.Address?.PostalCode,
            Country = establishment.Address?.Country,
            Type = establishment.Type,
            Phone = establishment.Phone,
            Email = establishment.Email,
            ManagerId = establishment.ManagerId,
            ManagerName = establishment.Manager != null ? 
                $"{establishment.Manager.FirstName} {establishment.Manager.LastName}" : null,
            LicenseNumber = establishment.LicenseNumber,
            CreatedAt = establishment.CreatedAt,
            LastDiagnosticDate = lastDiagnostic?.DiagnosticDate,
            LastDiagnosticScore = lastDiagnostic?.FinalScore
        };
    }
}
