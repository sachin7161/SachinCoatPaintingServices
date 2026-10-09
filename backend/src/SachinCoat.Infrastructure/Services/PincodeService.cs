
using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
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
                PincodeValue = p.PincodeValue,
                AreaId = p.AreaId,
                AreaName = _context.Areas
                    .Where(a => a.AreaId == p.AreaId)
                    .Select(a => a.AreaName)
                    .FirstOrDefault() ?? string.Empty,
                CityId = _context.Areas
                    .Where(a => a.AreaId == p.AreaId)
                    .Select(a => a.CityId)
                    .FirstOrDefault(),
                CityName = _context.Areas
                    .Where(a => a.AreaId == p.AreaId)
                    .Join(_context.Cities,
                        a => a.CityId,
                        c => c.CityId,
                        (a, c) => c.CityName)
                    .FirstOrDefault() ?? string.Empty,
                IsActive = p.IsActive,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<PincodeResponseDto?> GetByIdAsync(int id)
    {
        var pincodes = await GetAllAsync();
        return pincodes.FirstOrDefault(p => p.PincodeId == id);
    }

    public async Task<PincodeResponseDto> CreateAsync(PincodeCreateDto dto)
    {
        var areaExists = await _context.Areas
            .AnyAsync(a => a.AreaId == dto.AreaId && a.IsActive);

        if (!areaExists)
            throw new ArgumentException("Selected area does not exist or is inactive.");

        var value = dto.PincodeValue.Trim();

        if (value.Length != 6 || !value.All(char.IsDigit))
            throw new ArgumentException("Pincode must contain exactly 6 digits.");

        var pincode = new Pincode
        {
            PincodeValue = value,
            AreaId = dto.AreaId,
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

        var areaExists = await _context.Areas
            .AnyAsync(a => a.AreaId == dto.AreaId && a.IsActive);

        if (!areaExists)
            throw new ArgumentException("Selected area does not exist or is inactive.");

        var value = dto.PincodeValue.Trim();

        if (value.Length != 6 || !value.All(char.IsDigit))
            throw new ArgumentException("Pincode must contain exactly 6 digits.");

        pincode.PincodeValue = value;
        pincode.AreaId = dto.AreaId;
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
