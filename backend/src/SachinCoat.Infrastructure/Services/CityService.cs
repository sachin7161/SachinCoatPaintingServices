
using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class CityService : ICityService
{
    private readonly SachinCoatDbContext _context;

    public CityService(SachinCoatDbContext context)
    {
        _context = context;
    }

    public async Task<List<CityResponseDto>> GetAllAsync()
    {
        return await _context.Cities
            .AsNoTracking()
            .OrderBy(c => c.CityName)
            .Select(c => new CityResponseDto
            {
                CityId = c.CityId,
                CityName = c.CityName,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<CityResponseDto?> GetByIdAsync(int cityId)
    {
        return await _context.Cities
            .AsNoTracking()
            .Where(c => c.CityId == cityId)
            .Select(c => new CityResponseDto
            {
                CityId = c.CityId,
                CityName = c.CityName,
                IsActive = c.IsActive,
                CreatedAt = c.CreatedAt,
                UpdatedAt = c.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CityResponseDto> CreateAsync(
        CreateCityDto request)
    {
        var cityName = request.CityName.Trim();

        var exists = await _context.Cities
            .AnyAsync(c => c.CityName == cityName);

        if (exists)
        {
            throw new InvalidOperationException(
                "City already exists.");
        }

        var city = new City
        {
            CityName = cityName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _context.Cities.Add(city);

        await _context.SaveChangesAsync();

        return new CityResponseDto
        {
            CityId = city.CityId,
            CityName = city.CityName,
            IsActive = city.IsActive,
            CreatedAt = city.CreatedAt,
            UpdatedAt = city.UpdatedAt
        };
    }

    public async Task<CityResponseDto?> UpdateAsync(
        int cityId,
        UpdateCityDto request)
    {
        var city = await _context.Cities
            .FirstOrDefaultAsync(c => c.CityId == cityId);

        if (city == null)
        {
            return null;
        }

        var cityName = request.CityName.Trim();

        var duplicate = await _context.Cities
            .AnyAsync(c =>
                c.CityId != cityId &&
                c.CityName == cityName);

        if (duplicate)
        {
            throw new InvalidOperationException(
                "Another city with this name already exists.");
        }

        city.CityName = cityName;
        city.IsActive = request.IsActive;
        city.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new CityResponseDto
        {
            CityId = city.CityId,
            CityName = city.CityName,
            IsActive = city.IsActive,
            CreatedAt = city.CreatedAt,
            UpdatedAt = city.UpdatedAt
        };
    }

    public async Task<bool> DeleteAsync(int cityId)
    {
        var city = await _context.Cities
            .FirstOrDefaultAsync(c => c.CityId == cityId);

        if (city == null)
        {
            return false;
        }

        // Soft delete
        city.IsActive = false;
        city.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
