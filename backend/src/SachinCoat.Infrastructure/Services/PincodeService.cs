using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class PincodeService : IPincodeService
{
    private readonly SachinCoatDbContext _context;

    public PincodeService(SachinCoatDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PincodeResponseDto>> GetAllAsync()
    {
        return await _context.Pincodes
            .AsNoTracking()
            .Where(p => p.IsActive)
            .Select(p => new PincodeResponseDto
            {
                PincodeId = p.PincodeId,
                CityId = p.CityId,

                CityName = _context.Cities
                    .Where(c => c.CityId == p.CityId)
                    .Select(c => c.CityName)
                    .FirstOrDefault() ?? string.Empty,

                AreaId = p.AreaId,

                AreaName = _context.Areas
                    .Where(a => a.AreaId == p.AreaId)
                    .Select(a => a.AreaName)
                    .FirstOrDefault() ?? string.Empty,

                PincodeValue = p.PincodeValue,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<PincodeResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Pincodes
            .AsNoTracking()
            .Where(p => p.PincodeId == id && p.IsActive)
            .Select(p => new PincodeResponseDto
            {
                PincodeId = p.PincodeId,
                CityId = p.CityId,

                CityName = _context.Cities
                    .Where(c => c.CityId == p.CityId)
                    .Select(c => c.CityName)
                    .FirstOrDefault() ?? string.Empty,

                AreaId = p.AreaId,

                AreaName = _context.Areas
                    .Where(a => a.AreaId == p.AreaId)
                    .Select(a => a.AreaName)
                    .FirstOrDefault() ?? string.Empty,

                PincodeValue = p.PincodeValue,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PincodeResponseDto> CreateAsync(PincodeCreateDto dto)
    {
        var value = dto.PincodeValue.Trim();

        if (value.Length != 6 || !value.All(char.IsDigit))
            throw new ArgumentException("Pincode must contain exactly 6 digits.");

        var cityExists = await _context.Cities
            .AnyAsync(c => c.CityId == dto.CityId && c.IsActive);

        if (!cityExists)
            throw new ArgumentException("Selected city does not exist or is inactive.");

        if (dto.AreaId.HasValue)
        {
            var areaExists = await _context.Areas
                .AnyAsync(a =>
                    a.AreaId == dto.AreaId.Value &&
                    a.CityId == dto.CityId &&
                    a.IsActive);

            if (!areaExists)
                throw new ArgumentException(
                    "Selected area does not exist, is inactive, or does not belong to the selected city.");
        }

        var pincodeExists = await _context.Pincodes
            .AnyAsync(p => p.PincodeValue == value && p.IsActive);

        if (pincodeExists)
            throw new ArgumentException("This pincode already exists.");

        var pincode = new Pincode
        {
            CityId = dto.CityId,
            AreaId = dto.AreaId,
            PincodeValue = value,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Pincodes.Add(pincode);

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(pincode.PincodeId))!;
    }

    public async Task<bool> UpdateAsync(int id, PincodeUpdateDto dto)
    {
        var pincode = await _context.Pincodes
            .FirstOrDefaultAsync(p => p.PincodeId == id && p.IsActive);

        if (pincode == null)
            return false;

        var value = dto.PincodeValue.Trim();

        if (value.Length != 6 || !value.All(char.IsDigit))
            throw new ArgumentException("Pincode must contain exactly 6 digits.");

        var cityExists = await _context.Cities
            .AnyAsync(c => c.CityId == dto.CityId && c.IsActive);

        if (!cityExists)
            throw new ArgumentException("Selected city does not exist or is inactive.");

        if (dto.AreaId.HasValue)
        {
            var areaExists = await _context.Areas
                .AnyAsync(a =>
                    a.AreaId == dto.AreaId.Value &&
                    a.CityId == dto.CityId &&
                    a.IsActive);

            if (!areaExists)
                throw new ArgumentException(
                    "Selected area does not exist, is inactive, or does not belong to the selected city.");
        }

        var duplicateExists = await _context.Pincodes
            .AnyAsync(p =>
                p.PincodeValue == value &&
                p.PincodeId != id &&
                p.IsActive);

        if (duplicateExists)
            throw new ArgumentException("This pincode already exists.");

        pincode.CityId = dto.CityId;
        pincode.AreaId = dto.AreaId;
        pincode.PincodeValue = value;
        pincode.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pincode = await _context.Pincodes
            .FirstOrDefaultAsync(p => p.PincodeId == id && p.IsActive);

        if (pincode == null)
            return false;

        pincode.IsActive = false;
        pincode.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}