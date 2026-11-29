using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class WorkerServiceAreaService : IWorkerServiceAreaService
{
    private readonly SachinCoatDbContext _context;

    public WorkerServiceAreaService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<List<WorkerServiceAreaResponseDto>> GetAllAsync()
    {
        return await _context.WorkerServiceAreas
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new WorkerServiceAreaResponseDto
            {
                WorkerServiceAreaId = x.WorkerServiceAreaId,
                WorkerId = x.WorkerId,

                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                CityId = x.CityId,
                AreaId = x.AreaId,
                PincodeId = x.PincodeId,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                IsDeleted = x.IsDeleted
            })
            .ToListAsync();
    }

    // GET ACTIVE
    public async Task<List<WorkerServiceAreaResponseDto>> GetActiveAsync()
    {
        return await _context.WorkerServiceAreas
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive)
            .OrderBy(x => x.CityId)
            .Select(x => new WorkerServiceAreaResponseDto
            {
                WorkerServiceAreaId = x.WorkerServiceAreaId,
                WorkerId = x.WorkerId,

                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                CityId = x.CityId,
                AreaId = x.AreaId,
                PincodeId = x.PincodeId,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                IsDeleted = x.IsDeleted
            })
            .ToListAsync();
    }

    // GET BY WORKER ID
    public async Task<List<WorkerServiceAreaResponseDto>> GetByWorkerIdAsync(
        int workerId)
    {
        return await _context.WorkerServiceAreas
            .AsNoTracking()
            .Where(x => x.WorkerId == workerId && !x.IsDeleted)
            .OrderBy(x => x.CityId)
            .Select(x => new WorkerServiceAreaResponseDto
            {
                WorkerServiceAreaId = x.WorkerServiceAreaId,
                WorkerId = x.WorkerId,

                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                CityId = x.CityId,
                AreaId = x.AreaId,
                PincodeId = x.PincodeId,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                IsDeleted = x.IsDeleted
            })
            .ToListAsync();
    }

    // GET BY ID
    public async Task<WorkerServiceAreaResponseDto?> GetByIdAsync(int id)
    {
        return await _context.WorkerServiceAreas
            .AsNoTracking()
            .Where(x => x.WorkerServiceAreaId == id && !x.IsDeleted)
            .Select(x => new WorkerServiceAreaResponseDto
            {
                WorkerServiceAreaId = x.WorkerServiceAreaId,
                WorkerId = x.WorkerId,

                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                CityId = x.CityId,
                AreaId = x.AreaId,
                PincodeId = x.PincodeId,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                IsDeleted = x.IsDeleted
            })
            .FirstOrDefaultAsync();
    }

    // CREATE
    public async Task<WorkerServiceAreaResponseDto> CreateAsync(
        WorkerServiceAreaCreateDto dto)
    {
        await ValidateWorkerAsync(dto.WorkerId);
        ValidateLocationIds(dto.CityId, dto.AreaId, dto.PincodeId);

        bool duplicate = await _context.WorkerServiceAreas.AnyAsync(x =>
            x.WorkerId == dto.WorkerId &&
            x.CityId == dto.CityId &&
            x.AreaId == dto.AreaId &&
            x.PincodeId == dto.PincodeId &&
            !x.IsDeleted &&
            x.IsActive);

        if (duplicate)
        {
            throw new ArgumentException(
                "This service area is already assigned to this worker.");
        }

        var serviceArea = new WorkerServiceArea
        {
            WorkerId = dto.WorkerId,
            CityId = dto.CityId,
            AreaId = dto.AreaId,
            PincodeId = dto.PincodeId,
            IsActive = dto.IsActive,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.WorkerServiceAreas.Add(serviceArea);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(serviceArea.WorkerServiceAreaId))!;
    }

    // UPDATE
    public async Task<WorkerServiceAreaResponseDto?> UpdateAsync(
        int id,
        WorkerServiceAreaUpdateDto dto)
    {
        var serviceArea = await _context.WorkerServiceAreas
            .FirstOrDefaultAsync(x =>
                x.WorkerServiceAreaId == id &&
                !x.IsDeleted);

        if (serviceArea == null)
            return null;

        await ValidateWorkerAsync(dto.WorkerId);
        ValidateLocationIds(dto.CityId, dto.AreaId, dto.PincodeId);

        bool duplicate = await _context.WorkerServiceAreas.AnyAsync(x =>
            x.WorkerServiceAreaId != id &&
            x.WorkerId == dto.WorkerId &&
            x.CityId == dto.CityId &&
            x.AreaId == dto.AreaId &&
            x.PincodeId == dto.PincodeId &&
            !x.IsDeleted &&
            x.IsActive);

        if (duplicate)
        {
            throw new ArgumentException(
                "This service area is already assigned to this worker.");
        }

        serviceArea.WorkerId = dto.WorkerId;
        serviceArea.CityId = dto.CityId;
        serviceArea.AreaId = dto.AreaId;
        serviceArea.PincodeId = dto.PincodeId;
        serviceArea.IsActive = dto.IsActive;
        serviceArea.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var serviceArea = await _context.WorkerServiceAreas
            .FirstOrDefaultAsync(x =>
                x.WorkerServiceAreaId == id &&
                !x.IsDeleted);

        if (serviceArea == null)
            return false;

        serviceArea.IsDeleted = true;
        serviceArea.IsActive = false;
        serviceArea.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // VALIDATE WORKER
    private async Task ValidateWorkerAsync(int workerId)
    {
        bool exists = await _context.Workers.AnyAsync(x =>
            x.WorkerId == workerId &&
            !x.IsDeleted &&
            x.IsActive);

        if (!exists)
        {
            throw new ArgumentException(
                "Worker does not exist or is inactive.");
        }
    }

    // BASIC LOCATION ID VALIDATION
    private static void ValidateLocationIds(
        int cityId,
        int? areaId,
        int? pincodeId)
    {
        if (cityId <= 0)
            throw new ArgumentException("Valid CityId is required.");

        if (areaId.HasValue && areaId.Value <= 0)
            throw new ArgumentException("AreaId must be greater than zero.");

        if (pincodeId.HasValue && pincodeId.Value <= 0)
            throw new ArgumentException("PincodeId must be greater than zero.");
    }
}