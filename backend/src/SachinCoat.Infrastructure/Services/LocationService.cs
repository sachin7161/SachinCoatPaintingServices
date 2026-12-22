using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class LocationService : ILocationService
{
    private readonly SachinCoatDbContext _context;

    public LocationService(SachinCoatDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<LocationResponseDto>> GetAllAsync()
    {
        return await _context.Locations
            .AsNoTracking()
            .Where(l => l.IsActive && !l.IsDeleted)
            .Select(l => new LocationResponseDto
            {
                LocationId = l.LocationId,
                AddressLine = l.AddressLine,

                CityId = l.CityId,
                CityName = _context.Cities
                    .Where(c => c.CityId == l.CityId)
                    .Select(c => c.CityName)
                    .FirstOrDefault() ?? string.Empty,

                AreaId = l.AreaId,
                AreaName = _context.Areas
                    .Where(a => a.AreaId == l.AreaId)
                    .Select(a => a.AreaName)
                    .FirstOrDefault() ?? string.Empty,

                PincodeId = l.PincodeId,
                PincodeValue = _context.Pincodes
                    .Where(p => p.PincodeId == l.PincodeId)
                    .Select(p => p.PincodeValue)
                    .FirstOrDefault() ?? string.Empty,

                Latitude = l.Latitude,
                Longitude = l.Longitude,
                GoogleMapsUrl = l.GoogleMapsUrl,
                LocationAccuracy = l.LocationAccuracy,
                IsActive = l.IsActive,
                IsDeleted = l.IsDeleted,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt
            })
            .ToListAsync();
    }

    public async Task<LocationResponseDto?> GetByIdAsync(int id)
    {
        return await _context.Locations
            .AsNoTracking()
            .Where(l => l.LocationId == id && !l.IsDeleted)
            .Select(l => new LocationResponseDto
            {
                LocationId = l.LocationId,
                AddressLine = l.AddressLine,
                CityId = l.CityId,
                CityName = _context.Cities
                    .Where(c => c.CityId == l.CityId)
                    .Select(c => c.CityName)
                    .FirstOrDefault() ?? string.Empty,
                AreaId = l.AreaId,
                AreaName = _context.Areas
                    .Where(a => a.AreaId == l.AreaId)
                    .Select(a => a.AreaName)
                    .FirstOrDefault() ?? string.Empty,
                PincodeId = l.PincodeId,
                PincodeValue = _context.Pincodes
                    .Where(p => p.PincodeId == l.PincodeId)
                    .Select(p => p.PincodeValue)
                    .FirstOrDefault() ?? string.Empty,
                Latitude = l.Latitude,
                Longitude = l.Longitude,
                GoogleMapsUrl = l.GoogleMapsUrl,
                LocationAccuracy = l.LocationAccuracy,
                IsActive = l.IsActive,
                IsDeleted = l.IsDeleted,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<LocationResponseDto> CreateAsync(LocationCreateDto dto)
    {
        var cityExists = await _context.Cities
            .AnyAsync(c => c.CityId == dto.CityId);

        if (!cityExists)
            throw new ArgumentException("Selected city does not exist.");

        if (dto.AreaId.HasValue)
        {
            var areaExists = await _context.Areas
                .AnyAsync(a => a.AreaId == dto.AreaId.Value
                            && a.CityId == dto.CityId);

            if (!areaExists)
                throw new ArgumentException("Selected area does not belong to this city.");
        }

        if (dto.PincodeId.HasValue)
        {
            var pincodeExists = await _context.Pincodes
                .AnyAsync(p => p.PincodeId == dto.PincodeId.Value
                            && p.CityId == dto.CityId);

            if (!pincodeExists)
                throw new ArgumentException("Selected pincode does not belong to this city.");
        }

        var location = new Location
        {
            AddressLine = dto.AddressLine.Trim(),
            CityId = dto.CityId,
            AreaId = dto.AreaId,
            PincodeId = dto.PincodeId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            GoogleMapsUrl = dto.GoogleMapsUrl,
            LocationAccuracy = dto.LocationAccuracy,
            IsActive = true,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Locations.Add(location);

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(location.LocationId))!;
    }

    public async Task<bool> UpdateAsync(int id, LocationUpdateDto dto)
    {
        var location = await _context.Locations
            .FirstOrDefaultAsync(l => l.LocationId == id && !l.IsDeleted);

        if (location == null)
            return false;

        var cityExists = await _context.Cities
            .AnyAsync(c => c.CityId == dto.CityId);

        if (!cityExists)
            throw new ArgumentException("Selected city does not exist.");

        if (dto.AreaId.HasValue)
        {
            var areaExists = await _context.Areas
                .AnyAsync(a => a.AreaId == dto.AreaId.Value
                            && a.CityId == dto.CityId);

            if (!areaExists)
                throw new ArgumentException("Selected area does not belong to this city.");
        }

        if (dto.PincodeId.HasValue)
        {
            var pincodeExists = await _context.Pincodes
                .AnyAsync(p => p.PincodeId == dto.PincodeId.Value
                            && p.CityId == dto.CityId);

            if (!pincodeExists)
                throw new ArgumentException("Selected pincode does not belong to this city.");
        }

        location.AddressLine = dto.AddressLine.Trim();
        location.CityId = dto.CityId;
        location.AreaId = dto.AreaId;
        location.PincodeId = dto.PincodeId;
        location.Latitude = dto.Latitude;
        location.Longitude = dto.Longitude;
        location.GoogleMapsUrl = dto.GoogleMapsUrl;
        location.LocationAccuracy = dto.LocationAccuracy;
        location.IsActive = true;
        location.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var location = await _context.Locations
            .FirstOrDefaultAsync(l => l.LocationId == id && !l.IsDeleted);

        if (location == null)
            return false;

        var isBusinessLocation = await _context.BusinessProfiles
            .AnyAsync(profile =>
                profile.LocationId == id &&
                !profile.IsDeleted);

        if (isBusinessLocation)
        {
            throw new InvalidOperationException(
                "This location is assigned to the business profile. Unlink it before deleting.");
        }

        location.IsActive = false;
        location.IsDeleted = true;
        location.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}