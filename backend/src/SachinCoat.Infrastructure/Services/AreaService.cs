
using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class AreaService : IAreaService
{
    private readonly SachinCoatDbContext _context;

    public AreaService(SachinCoatDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<AreaResponseDto>> GetAllAsync()
    {
        return await _context.Areas
            .AsNoTracking()
            .Where(a => a.IsActive)
            .Select(a => new AreaResponseDto
            {
                AreaId = a.AreaId,
                AreaName = a.AreaName,
                CityId = a.CityId,
                CityName = _context.Cities
                    .Where(c => c.CityId == a.CityId)
                    .Select(c => c.CityName)
                    .FirstOrDefault() ?? string.Empty,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<AreaResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Areas
            .AsNoTracking()
            .Where(a => a.AreaId == id && a.IsActive)
            .Select(a => new AreaResponseDto
            {
                AreaId = a.AreaId,
                AreaName = a.AreaName,
                CityId = a.CityId,
                CityName = _context.Cities
                    .Where(c => c.CityId == a.CityId)
                    .Select(c => c.CityName)
                    .FirstOrDefault() ?? string.Empty,
                IsActive = a.IsActive,
                CreatedAt = a.CreatedAt,
                UpdatedAt = a.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<AreaResponseDto> CreateAsync(AreaCreateDto dto)
    {
        var cityExists = await _context.Cities
            .AnyAsync(c => c.CityId == dto.CityId && c.IsActive);

        if (!cityExists)
        {
            throw new ArgumentException(
                "Selected city does not exist or is inactive.");
        }

        var area = new Area
        {
            AreaName = dto.AreaName.Trim(),
            CityId = dto.CityId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Areas.Add(area);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(area.AreaId))!;
    }

    public async Task<bool> UpdateAsync(int id, AreaUpdateDto dto)
    {
        var area = await _context.Areas
            .FirstOrDefaultAsync(a => a.AreaId == id && a.IsActive);

        if (area == null)
            return false;

        var cityExists = await _context.Cities
            .AnyAsync(c => c.CityId == dto.CityId && c.IsActive);

        if (!cityExists)
        {
            throw new ArgumentException(
                "Selected city does not exist or is inactive.");
        }

        area.AreaName = dto.AreaName.Trim();
        area.CityId = dto.CityId;
        area.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var area = await _context.Areas
            .FirstOrDefaultAsync(a => a.AreaId == id && a.IsActive);

        if (area == null)
            return false;

        area.IsActive = false;
        area.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
