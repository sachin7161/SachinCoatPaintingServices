using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class ServiceService : IServiceService
{
    private readonly SachinCoatDbContext _context;

    public ServiceService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<IEnumerable<ServiceResponseDto>> GetAllAsync()
    {
        return await _context.Services
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => MapToDto(x))
            .ToListAsync();
    }

    // GET BY ID
    public async Task<ServiceResponseDto?> GetByIdAsync(int id)
    {
        var service = await _context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ServiceId == id &&
                !x.IsDeleted);

        return service == null ? null : MapToDto(service);
    }

    // CREATE
    public async Task<ServiceResponseDto?> CreateAsync(ServiceCreateDto dto)
    {
        var service = new Service
        {
            ServiceName = dto.ServiceName.Trim(),
            Description = dto.Description?.Trim(),
            IsActive = dto.IsActive,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = null
        };

        _context.Services.Add(service);

        await _context.SaveChangesAsync();

        return MapToDto(service);
    }

    // UPDATE
    public async Task<ServiceResponseDto?> UpdateAsync(int id, ServiceUpdateDto dto)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(x =>
                x.ServiceId == id &&
                !x.IsDeleted);

        if (service == null)
            return null;

        service.ServiceName = dto.ServiceName.Trim();
        service.Description = dto.Description?.Trim();
        service.IsActive = dto.IsActive;
        service.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(service);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(x =>
                x.ServiceId == id &&
                !x.IsDeleted);

        if (service == null)
            return false;

        service.IsDeleted = true;
        service.IsActive = false;
        service.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // MAPPING
    private static ServiceResponseDto MapToDto(Service service)
    {
        return new ServiceResponseDto
        {
            ServiceId = service.ServiceId,
            ServiceName = service.ServiceName,
            Description = service.Description,
            IsActive = service.IsActive,
            IsDeleted = service.IsDeleted,
            CreatedAt = service.CreatedAt,
            UpdatedAt = service.UpdatedAt
        };
    }
}