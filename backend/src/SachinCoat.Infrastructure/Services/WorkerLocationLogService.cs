
using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class WorkerLocationLogService : IWorkerLocationLogService
{
    private readonly SachinCoatDbContext _context;

    public WorkerLocationLogService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<List<WorkerLocationLogResponseDto>> GetAllAsync()
    {
        return await _context.WorkerLocationLogs
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.RecordedAt)
            .Select(x => new WorkerLocationLogResponseDto
            {
                WorkerLocationLogId = x.WorkerLocationLogId,
                WorkerId = x.WorkerId,

                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                WorkerPhone = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId)
                    .Select(w => w.Phone)
                    .FirstOrDefault(),

                Latitude = x.Latitude,
                Longitude = x.Longitude,
                AccuracyMeters = x.AccuracyMeters,
                RecordedAt = x.RecordedAt,
                UpdatedAt = x.UpdatedAt,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted
            })
            .ToListAsync();
    }

    // GET ACTIVE LOCATION LOGS
    public async Task<List<WorkerLocationLogResponseDto>> GetActiveAsync()
    {
        return await _context.WorkerLocationLogs
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive)
            .OrderByDescending(x => x.RecordedAt)
            .Select(x => new WorkerLocationLogResponseDto
            {
                WorkerLocationLogId = x.WorkerLocationLogId,
                WorkerId = x.WorkerId,

                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                WorkerPhone = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.Phone)
                    .FirstOrDefault(),

                Latitude = x.Latitude,
                Longitude = x.Longitude,
                AccuracyMeters = x.AccuracyMeters,
                RecordedAt = x.RecordedAt,
                UpdatedAt = x.UpdatedAt,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted
            })
            .ToListAsync();
    }

    // GET LOCATION HISTORY BY WORKER ID
    public async Task<List<WorkerLocationLogResponseDto>> GetByWorkerIdAsync(
        int workerId)
    {
        return await _context.WorkerLocationLogs
            .AsNoTracking()
            .Where(x =>
                x.WorkerId == workerId &&
                !x.IsDeleted)
            .OrderByDescending(x => x.RecordedAt)
            .Select(x => new WorkerLocationLogResponseDto
            {
                WorkerLocationLogId = x.WorkerLocationLogId,
                WorkerId = x.WorkerId,

                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                WorkerPhone = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.Phone)
                    .FirstOrDefault(),

                Latitude = x.Latitude,
                Longitude = x.Longitude,
                AccuracyMeters = x.AccuracyMeters,
                RecordedAt = x.RecordedAt,
                UpdatedAt = x.UpdatedAt,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted
            })
            .ToListAsync();
    }

    // GET BY ID
    public async Task<WorkerLocationLogResponseDto?> GetByIdAsync(long id)
    {
        return await _context.WorkerLocationLogs
            .AsNoTracking()
            .Where(x =>
                x.WorkerLocationLogId == id &&
                !x.IsDeleted)
            .Select(x => new WorkerLocationLogResponseDto
            {
                WorkerLocationLogId = x.WorkerLocationLogId,
                WorkerId = x.WorkerId,

                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                WorkerPhone = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.Phone)
                    .FirstOrDefault(),

                Latitude = x.Latitude,
                Longitude = x.Longitude,
                AccuracyMeters = x.AccuracyMeters,
                RecordedAt = x.RecordedAt,
                UpdatedAt = x.UpdatedAt,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted
            })
            .FirstOrDefaultAsync();
    }

    // CREATE
    public async Task<WorkerLocationLogResponseDto> CreateAsync(
        WorkerLocationLogCreateDto dto)
    {
        await ValidateWorkerAsync(dto.WorkerId);

        ValidateCoordinates(dto.Latitude, dto.Longitude);
        ValidateAccuracy(dto.AccuracyMeters);

        var locationLog = new WorkerLocationLog
        {
            WorkerId = dto.WorkerId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            AccuracyMeters = dto.AccuracyMeters,
            RecordedAt = dto.RecordedAt ?? DateTime.UtcNow,
            IsActive = dto.IsActive,
            IsDeleted = false
        };

        _context.WorkerLocationLogs.Add(locationLog);

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(locationLog.WorkerLocationLogId))!;
    }

    // UPDATE
    public async Task<WorkerLocationLogResponseDto?> UpdateAsync(
        long id,
        WorkerLocationLogUpdateDto dto)
    {
        var locationLog = await _context.WorkerLocationLogs
            .FirstOrDefaultAsync(x =>
                x.WorkerLocationLogId == id &&
                !x.IsDeleted);

        if (locationLog == null)
            return null;

        await ValidateWorkerAsync(dto.WorkerId);

        ValidateCoordinates(dto.Latitude, dto.Longitude);
        ValidateAccuracy(dto.AccuracyMeters);

        locationLog.WorkerId = dto.WorkerId;
        locationLog.Latitude = dto.Latitude;
        locationLog.Longitude = dto.Longitude;
        locationLog.AccuracyMeters = dto.AccuracyMeters;
        locationLog.RecordedAt = dto.RecordedAt;
        locationLog.IsActive = dto.IsActive;
        locationLog.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(long id)
    {
        var locationLog = await _context.WorkerLocationLogs
            .FirstOrDefaultAsync(x =>
                x.WorkerLocationLogId == id &&
                !x.IsDeleted);

        if (locationLog == null)
            return false;

        locationLog.IsDeleted = true;
        locationLog.IsActive = false;
        locationLog.UpdatedAt = DateTime.UtcNow;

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

    // VALIDATE LATITUDE AND LONGITUDE
    private static void ValidateCoordinates(
        decimal latitude,
        decimal longitude)
    {
        if (latitude < -90 || latitude > 90)
        {
            throw new ArgumentException(
                "Latitude must be between -90 and 90.");
        }

        if (longitude < -180 || longitude > 180)
        {
            throw new ArgumentException(
                "Longitude must be between -180 and 180.");
        }
    }

    // VALIDATE ACCURACY
    private static void ValidateAccuracy(decimal? accuracyMeters)
    {
        if (accuracyMeters.HasValue && accuracyMeters.Value < 0)
        {
            throw new ArgumentException(
                "Accuracy meters cannot be negative.");
        }
    }
}
