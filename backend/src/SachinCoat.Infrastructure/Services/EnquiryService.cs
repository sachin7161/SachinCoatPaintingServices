using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class EnquiryService : IEnquiryService
{
    private readonly SachinCoatDbContext _context;

    public EnquiryService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<IEnumerable<EnquiryResponseDto>> GetAllAsync()
    {
        return await _context.Enquiries
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => MapToDto(x))
            .ToListAsync();
    }

    // GET BY ID
    public async Task<EnquiryResponseDto?> GetByIdAsync(int id)
    {
        var enquiry = await _context.Enquiries
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.EnquiryId == id &&
                !x.IsDeleted);

        return enquiry == null ? null : MapToDto(enquiry);
    }

    // CREATE
    public async Task<EnquiryResponseDto?> CreateAsync(EnquiryCreateDto dto)
    {
        var referencesValid = await ValidateReferencesAsync(
            dto.ClientId,
            dto.ServiceId,
            dto.LocationId);

        if (!referencesValid)
            return null;

        var enquiry = new Enquiry
        {
            ClientId = dto.ClientId,
            ServiceId = dto.ServiceId,
            LocationId = dto.LocationId,

            Name = dto.Name.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email?.Trim(),
            Message = dto.Message?.Trim(),

            Status = "New",
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _context.Enquiries.Add(enquiry);

        await _context.SaveChangesAsync();

        return MapToDto(enquiry);
    }

    // UPDATE
    public async Task<EnquiryResponseDto?> UpdateAsync(
        int id,
        EnquiryUpdateDto dto)
    {
        var enquiry = await _context.Enquiries
            .FirstOrDefaultAsync(x =>
                x.EnquiryId == id &&
                !x.IsDeleted);

        if (enquiry == null)
            return null;

        var referencesValid = await ValidateReferencesAsync(
            dto.ClientId,
            dto.ServiceId,
            dto.LocationId);

        if (!referencesValid)
            return null;

        enquiry.ClientId = dto.ClientId;
        enquiry.ServiceId = dto.ServiceId;
        enquiry.LocationId = dto.LocationId;

        enquiry.Name = dto.Name.Trim();
        enquiry.Phone = dto.Phone.Trim();
        enquiry.Email = dto.Email?.Trim();
        enquiry.Message = dto.Message?.Trim();
        enquiry.Status = dto.Status.Trim();

        enquiry.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(enquiry);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var enquiry = await _context.Enquiries
            .FirstOrDefaultAsync(x =>
                x.EnquiryId == id &&
                !x.IsDeleted);

        if (enquiry == null)
            return false;

        enquiry.IsDeleted = true;
        enquiry.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // VALIDATE OPTIONAL FOREIGN REFERENCES
    private async Task<bool> ValidateReferencesAsync(
        int? clientId,
        int? serviceId,
        int? locationId)
    {
        if (clientId.HasValue)
        {
            var clientExists = await _context.Clients
                .AnyAsync(x =>
                    x.ClientId == clientId.Value &&
                    !x.IsDeleted);

            if (!clientExists)
                return false;
        }

        if (serviceId.HasValue)
        {
            var serviceExists = await _context.Services
                .AnyAsync(x =>
                    x.ServiceId == serviceId.Value &&
                    !x.IsDeleted);

            if (!serviceExists)
                return false;
        }

        if (locationId.HasValue)
        {
            var locationExists = await _context.Locations
                .AnyAsync(x => x.LocationId == locationId.Value);

            if (!locationExists)
                return false;
        }

        return true;
    }

    // MAPPING
    private static EnquiryResponseDto MapToDto(Enquiry enquiry)
    {
        return new EnquiryResponseDto
        {
            EnquiryId = enquiry.EnquiryId,
            ClientId = enquiry.ClientId,
            ServiceId = enquiry.ServiceId,
            LocationId = enquiry.LocationId,
            Name = enquiry.Name,
            Phone = enquiry.Phone,
            Email = enquiry.Email,
            Message = enquiry.Message,
            Status = enquiry.Status,
            IsDeleted = enquiry.IsDeleted,
            CreatedAt = enquiry.CreatedAt,
            UpdatedAt = enquiry.UpdatedAt
        };
    }
}