using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class BusinessProfileService : IBusinessProfileService
{
    private readonly SachinCoatDbContext _context;

    public BusinessProfileService(SachinCoatDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BusinessProfileResponseDto>> GetAllAsync()
    {
        return await _context.BusinessProfiles
            .AsNoTracking()
            .Where(b => !b.IsDeleted)
            .Select(b => new BusinessProfileResponseDto
            {
                BusinessProfileId = b.BusinessProfileId,
                BusinessName = b.BusinessName,
                Tagline = b.Tagline,
                Phone = b.Phone,
                WhatsApp = b.WhatsApp,
                Email = b.Email,
                LocationId = b.LocationId,
                Address = b.Address,
                About = b.About,
                Website = b.Website,
                IsActive = b.IsActive,
                IsDeleted = b.IsDeleted,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<BusinessProfileResponseDto?> GetByIdAsync(int id)
    {
        return await _context.BusinessProfiles
            .AsNoTracking()
            .Where(b => b.BusinessProfileId == id && !b.IsDeleted)
            .Select(b => new BusinessProfileResponseDto
            {
                BusinessProfileId = b.BusinessProfileId,
                BusinessName = b.BusinessName,
                Tagline = b.Tagline,
                Phone = b.Phone,
                WhatsApp = b.WhatsApp,
                Email = b.Email,
                LocationId = b.LocationId,
                Address = b.Address,
                About = b.About,
                Website = b.Website,
                IsActive = b.IsActive,
                IsDeleted = b.IsDeleted,
                CreatedAt = b.CreatedAt,
                UpdatedAt = b.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<BusinessProfileResponseDto> CreateAsync(
        BusinessProfileCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.BusinessName))
            throw new ArgumentException("Business name is required.");

        await ValidateLocationAsync(dto.LocationId);

        var businessProfile = new BusinessProfile
        {
            BusinessName = dto.BusinessName.Trim(),
            Tagline = dto.Tagline?.Trim(),
            Phone = dto.Phone?.Trim(),
            WhatsApp = dto.WhatsApp?.Trim(),
            Email = dto.Email?.Trim(),
            LocationId = dto.LocationId,
            Address = dto.Address?.Trim(),
            About = dto.About?.Trim(),
            Website = dto.Website?.Trim(),
            IsActive = dto.IsActive,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.BusinessProfiles.Add(businessProfile);

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(businessProfile.BusinessProfileId))!;
    }

    public async Task<bool> UpdateAsync(
        int id,
        BusinessProfileUpdateDto dto)
    {
        var businessProfile = await _context.BusinessProfiles
            .FirstOrDefaultAsync(b =>
                b.BusinessProfileId == id && !b.IsDeleted);

        if (businessProfile == null)
            return false;

        if (string.IsNullOrWhiteSpace(dto.BusinessName))
            throw new ArgumentException("Business name is required.");

        await ValidateLocationAsync(dto.LocationId);

        businessProfile.BusinessName = dto.BusinessName.Trim();
        businessProfile.Tagline = dto.Tagline?.Trim();
        businessProfile.Phone = dto.Phone?.Trim();
        businessProfile.WhatsApp = dto.WhatsApp?.Trim();
        businessProfile.Email = dto.Email?.Trim();
        businessProfile.LocationId = dto.LocationId;
        businessProfile.Address = dto.Address?.Trim();
        businessProfile.About = dto.About?.Trim();
        businessProfile.Website = dto.Website?.Trim();
        businessProfile.IsActive = dto.IsActive;
        businessProfile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task ValidateLocationAsync(int? locationId)
    {
        if (locationId.HasValue &&
            !await _context.Locations.AnyAsync(
                location =>
                    location.LocationId == locationId.Value &&
                    location.IsActive &&
                    !location.IsDeleted))
        {
            throw new ArgumentException("The selected business location does not exist.");
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var businessProfile = await _context.BusinessProfiles
            .FirstOrDefaultAsync(b =>
                b.BusinessProfileId == id && !b.IsDeleted);

        if (businessProfile == null)
            return false;

        businessProfile.IsDeleted = true;
        businessProfile.IsActive = false;
        businessProfile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}