using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class WorkerAssignmentService : IWorkerAssignmentService
{
    private readonly SachinCoatDbContext _context;

    public WorkerAssignmentService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL (Admin)
    public async Task<List<WorkerAssignmentResponseDto>> GetAllAsync()
    {
        return await _context.WorkerAssignments
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.AssignedDate)
            .Select(x => new WorkerAssignmentResponseDto
            {
                WorkerAssignmentId = x.WorkerAssignmentId,
                ProjectId = x.ProjectId,
                ProjectName = _context.Projects
                    .Where(p => p.ProjectId == x.ProjectId)
                    .Select(p => p.ProjectName)
                    .FirstOrDefault(),

                WorkerId = x.WorkerId,
                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                WorkerPhone = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId)
                    .Select(w => w.Phone)
                    .FirstOrDefault(),

                AssignedDate = x.AssignedDate,
                IsPrimaryWorker = x.IsPrimaryWorker,
                Notes = x.Notes,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted
            })
            .ToListAsync();
    }

    // GET ACTIVE ASSIGNMENTS
    public async Task<List<WorkerAssignmentResponseDto>> GetActiveAsync()
    {
        return await _context.WorkerAssignments
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive)
            .OrderByDescending(x => x.IsPrimaryWorker)
            .ThenByDescending(x => x.AssignedDate)
            .Select(x => new WorkerAssignmentResponseDto
            {
                WorkerAssignmentId = x.WorkerAssignmentId,
                ProjectId = x.ProjectId,
                ProjectName = _context.Projects
                    .Where(p => p.ProjectId == x.ProjectId && !p.IsDeleted)
                    .Select(p => p.ProjectName)
                    .FirstOrDefault(),

                WorkerId = x.WorkerId,
                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                WorkerPhone = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId && !w.IsDeleted)
                    .Select(w => w.Phone)
                    .FirstOrDefault(),

                AssignedDate = x.AssignedDate,
                IsPrimaryWorker = x.IsPrimaryWorker,
                Notes = x.Notes,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted
            })
            .ToListAsync();
    }

    // GET BY ID
    public async Task<WorkerAssignmentResponseDto?> GetByIdAsync(int id)
    {
        return await _context.WorkerAssignments
            .AsNoTracking()
            .Where(x => x.WorkerAssignmentId == id && !x.IsDeleted)
            .Select(x => new WorkerAssignmentResponseDto
            {
                WorkerAssignmentId = x.WorkerAssignmentId,
                ProjectId = x.ProjectId,
                ProjectName = _context.Projects
                    .Where(p => p.ProjectId == x.ProjectId)
                    .Select(p => p.ProjectName)
                    .FirstOrDefault(),

                WorkerId = x.WorkerId,
                WorkerName = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId)
                    .Select(w => w.FullName)
                    .FirstOrDefault(),

                WorkerPhone = _context.Workers
                    .Where(w => w.WorkerId == x.WorkerId)
                    .Select(w => w.Phone)
                    .FirstOrDefault(),

                AssignedDate = x.AssignedDate,
                IsPrimaryWorker = x.IsPrimaryWorker,
                Notes = x.Notes,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt,
                IsActive = x.IsActive,
                IsDeleted = x.IsDeleted
            })
            .FirstOrDefaultAsync();
    }

    // CREATE
    public async Task<WorkerAssignmentResponseDto> CreateAsync(
        WorkerAssignmentCreateDto dto)
    {
        await ValidateProjectAsync(dto.ProjectId);
        await ValidateWorkerAsync(dto.WorkerId);

        // Prevent duplicate active assignment for same project and worker
        bool alreadyAssigned = await _context.WorkerAssignments.AnyAsync(x =>
            x.ProjectId == dto.ProjectId &&
            x.WorkerId == dto.WorkerId &&
            !x.IsDeleted &&
            x.IsActive);

        if (alreadyAssigned)
            throw new ArgumentException(
                "This worker is already assigned to this project.");

        // Only one primary worker per project
        if (dto.IsPrimaryWorker)
        {
            await ResetPrimaryWorkerAsync(dto.ProjectId);
        }

        var assignment = new WorkerAssignment
        {
            ProjectId = dto.ProjectId,
            WorkerId = dto.WorkerId,
            AssignedDate = dto.AssignedDate ?? DateTime.UtcNow,
            IsPrimaryWorker = dto.IsPrimaryWorker,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            IsActive = dto.IsActive,
            IsDeleted = false
        };

        _context.WorkerAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(assignment.WorkerAssignmentId))!;
    }

    // UPDATE
    public async Task<WorkerAssignmentResponseDto?> UpdateAsync(
        int id,
        WorkerAssignmentUpdateDto dto)
    {
        var assignment = await _context.WorkerAssignments
            .FirstOrDefaultAsync(x =>
                x.WorkerAssignmentId == id && !x.IsDeleted);

        if (assignment == null)
            return null;

        await ValidateProjectAsync(dto.ProjectId);
        await ValidateWorkerAsync(dto.WorkerId);

        // Prevent duplicate assignment except current record
        bool alreadyAssigned = await _context.WorkerAssignments.AnyAsync(x =>
            x.WorkerAssignmentId != id &&
            x.ProjectId == dto.ProjectId &&
            x.WorkerId == dto.WorkerId &&
            !x.IsDeleted &&
            x.IsActive);

        if (alreadyAssigned)
            throw new ArgumentException(
                "This worker is already assigned to this project.");

        if (dto.IsPrimaryWorker)
        {
            await ResetPrimaryWorkerAsync(dto.ProjectId);
        }

        assignment.ProjectId = dto.ProjectId;
        assignment.WorkerId = dto.WorkerId;
        assignment.AssignedDate = dto.AssignedDate;
        assignment.IsPrimaryWorker = dto.IsPrimaryWorker;
        assignment.Notes = dto.Notes;
        assignment.IsActive = dto.IsActive;
        assignment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    // SOFT DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var assignment = await _context.WorkerAssignments
            .FirstOrDefaultAsync(x =>
                x.WorkerAssignmentId == id && !x.IsDeleted);

        if (assignment == null)
            return false;

        assignment.IsDeleted = true;
        assignment.IsActive = false;
        assignment.IsPrimaryWorker = false;
        assignment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    // VALIDATE PROJECT
    private async Task ValidateProjectAsync(int projectId)
    {
        bool exists = await _context.Projects.AnyAsync(x =>
            x.ProjectId == projectId &&
            !x.IsDeleted &&
            x.IsActive);

        if (!exists)
            throw new ArgumentException(
                "Project does not exist or is inactive.");
    }

    // VALIDATE WORKER
    private async Task ValidateWorkerAsync(int workerId)
    {
        bool exists = await _context.Workers.AnyAsync(x =>
            x.WorkerId == workerId &&
            !x.IsDeleted &&
            x.IsActive &&
            x.IsAvailable);

        if (!exists)
            throw new ArgumentException(
                "Worker does not exist, is inactive, or is unavailable.");
    }

    // RESET PRIMARY WORKER FOR PROJECT
    private async Task ResetPrimaryWorkerAsync(int projectId)
    {
        var primaryAssignments = await _context.WorkerAssignments
            .Where(x =>
                x.ProjectId == projectId &&
                x.IsPrimaryWorker &&
                !x.IsDeleted)
            .ToListAsync();

        foreach (var item in primaryAssignments)
        {
            item.IsPrimaryWorker = false;
            item.UpdatedAt = DateTime.UtcNow;
        }
    }
}