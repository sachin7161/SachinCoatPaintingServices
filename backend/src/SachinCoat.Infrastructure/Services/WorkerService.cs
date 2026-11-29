using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class WorkerService : IWorkerService
{
    private readonly SachinCoatDbContext _context;

    public WorkerService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL - Admin
    public async Task<IEnumerable<WorkerResponseDto>> GetAllAsync()
    {
        var workers = await _context.Workers
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return workers.Select(MapToDto);
    }

    // GET AVAILABLE - Public Website
    public async Task<IEnumerable<WorkerResponseDto>> GetAvailableAsync()
    {
        var workers = await _context.Workers
            .AsNoTracking()
            .Where(x =>
                !x.IsDeleted &&
                x.IsActive &&
                x.IsAvailable)
            .OrderBy(x => x.FullName)
            .ToListAsync();

        return workers.Select(MapToDto);
    }

    // GET BY ID
    public async Task<WorkerResponseDto?> GetByIdAsync(int id)
    {
        var worker = await _context.Workers
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.WorkerId == id &&
                !x.IsDeleted);

        return worker == null ? null : MapToDto(worker);
    }

    // CREATE
    public async Task<WorkerResponseDto> CreateAsync(WorkerCreateDto dto)
    {
        ValidateExperience(dto.ExperienceYears);

        var worker = new Worker
        {
            FullName = dto.FullName.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email?.Trim(),
            Specialization = dto.Specialization?.Trim(),
            ExperienceYears = dto.ExperienceYears,

            IsAvailable = dto.IsAvailable,
            IsActive = dto.IsActive,
            IsDeleted = false,

            CreatedAt = DateTime.UtcNow
        };

        _context.Workers.Add(worker);
        await _context.SaveChangesAsync();

        return MapToDto(worker);
    }

    // UPDATE
    public async Task<WorkerResponseDto?> UpdateAsync(
        int id,
        WorkerUpdateDto dto)
    {
        var worker = await _context.Workers
            .FirstOrDefaultAsync(x =>
                x.WorkerId == id &&
                !x.IsDeleted);

        if (worker == null)
            return null;

        ValidateExperience(dto.ExperienceYears);

        worker.FullName = dto.FullName.Trim();
        worker.Phone = dto.Phone.Trim();
        worker.Email = dto.Email?.Trim();
        worker.Specialization = dto.Specialization?.Trim();
        worker.ExperienceYears = dto.ExperienceYears;

        worker.IsAvailable = dto.IsAvailable;
        worker.IsActive = dto.IsActive;
        worker.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(worker);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var worker = await _context.Workers
            .FirstOrDefaultAsync(x =>
                x.WorkerId == id &&
                !x.IsDeleted);

        if (worker == null)
            return false;

        worker.IsDeleted = true;
        worker.IsActive = false;
        worker.IsAvailable = false;
        worker.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // VALIDATION
    private static void ValidateExperience(int? experienceYears)
    {
        if (experienceYears.HasValue &&
            experienceYears.Value < 0)
        {
            throw new ArgumentException(
                "ExperienceYears cannot be negative.");
        }
    }

    // MAPPING
    private static WorkerResponseDto MapToDto(Worker worker)
    {
        return new WorkerResponseDto
        {
            WorkerId = worker.WorkerId,
            FullName = worker.FullName,
            Phone = worker.Phone,
            Email = worker.Email,
            Specialization = worker.Specialization,
            ExperienceYears = worker.ExperienceYears,
            IsAvailable = worker.IsAvailable,
            IsActive = worker.IsActive,
            IsDeleted = worker.IsDeleted,
            CreatedAt = worker.CreatedAt,
            UpdatedAt = worker.UpdatedAt
        };
    }
}