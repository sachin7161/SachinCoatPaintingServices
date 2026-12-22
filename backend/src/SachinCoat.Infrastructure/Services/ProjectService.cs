using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class ProjectService : IProjectService
{
    private readonly SachinCoatDbContext _context;

    public ProjectService(SachinCoatDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProjectResponseDto>> GetAllAsync()
    {
        var projects = await _context.Projects
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return projects.Select(MapToDto);
    }

    public async Task<IEnumerable<PublicProjectDto>> GetPublicPortfolioAsync()
    {
        return await _context.Projects
            .AsNoTracking()
            .Where(project => project.IsActive && !project.IsDeleted)
            .OrderByDescending(project => project.CreatedAt)
            .Take(6)
            .Select(project => new PublicProjectDto
            {
                ProjectId = project.ProjectId,
                ProjectName = project.ProjectName,
                ImageUrl = project.ImageUrl,
                Description = project.Description,
                Status = project.Status
            })
            .ToListAsync();
    }

    public async Task<ProjectResponseDto?> GetByIdAsync(int id)
    {
        var project = await _context.Projects
            .AsNoTracking()
            .FirstOrDefaultAsync(x =>
                x.ProjectId == id && !x.IsDeleted);

        return project == null ? null : MapToDto(project);
    }

    public async Task<ProjectResponseDto> CreateAsync(ProjectCreateDto dto)
    {
        await ValidateReferencesAsync(
            dto.ClientId,
            dto.ServiceId,
            dto.LocationId);

        ValidateDates(dto.StartDate, dto.EndDate);
        ValidateAmounts(dto.EstimatedAmount, dto.FinalAmount);

        var project = new Project
        {
            ClientId = dto.ClientId,
            ServiceId = dto.ServiceId,
            LocationId = dto.LocationId,
            ProjectName = dto.ProjectName.Trim(),
            Description = dto.Description,
            StartDate = dto.StartDate?.Date,
            EndDate = dto.EndDate?.Date,
            Status = "Pending",
            EstimatedAmount = dto.EstimatedAmount,
            FinalAmount = dto.FinalAmount,
            IsActive = dto.IsActive,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return MapToDto(project);
    }

    public async Task<ProjectResponseDto?> UpdateAsync(
        int id,
        ProjectUpdateDto dto)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(x =>
                x.ProjectId == id && !x.IsDeleted);

        if (project == null)
            return null;

        await ValidateReferencesAsync(
            dto.ClientId,
            dto.ServiceId,
            dto.LocationId);

        ValidateDates(dto.StartDate, dto.EndDate);
        ValidateAmounts(dto.EstimatedAmount, dto.FinalAmount);
        ValidateStatus(dto.Status);

        project.ClientId = dto.ClientId;
        project.ServiceId = dto.ServiceId;
        project.LocationId = dto.LocationId;
        project.ProjectName = dto.ProjectName.Trim();
        project.Description = dto.Description;
        project.StartDate = dto.StartDate?.Date;
        project.EndDate = dto.EndDate?.Date;
        project.Status = dto.Status.Trim();
        project.EstimatedAmount = dto.EstimatedAmount;
        project.FinalAmount = dto.FinalAmount;
        project.IsActive = dto.IsActive;
        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(project);
    }

    public async Task<ProjectResponseDto?> UpdateImageAsync(
        int id,
        string imageUrl)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(x =>
                x.ProjectId == id && !x.IsDeleted);

        if (project == null)
            return null;

        project.ImageUrl = imageUrl;
        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(project);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(x =>
                x.ProjectId == id && !x.IsDeleted);

        if (project == null)
            return false;

        project.IsDeleted = true;
        project.IsActive = false;
        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task ValidateReferencesAsync(
        int clientId,
        int serviceId,
        int locationId)
    {
        var clientExists = await _context.Clients
            .AnyAsync(x => x.ClientId == clientId && !x.IsDeleted);

        if (!clientExists)
            throw new ArgumentException("Invalid or deleted ClientId.");

        var serviceExists = await _context.Services
            .AnyAsync(x => x.ServiceId == serviceId && !x.IsDeleted);

        if (!serviceExists)
            throw new ArgumentException("Invalid or deleted ServiceId.");

        var locationExists = await _context.Locations
            .AnyAsync(x => x.LocationId == locationId);

        if (!locationExists)
            throw new ArgumentException("Invalid LocationId.");
    }

    private static void ValidateDates(DateTime? startDate, DateTime? endDate)
    {
        if (startDate.HasValue &&
            endDate.HasValue &&
            endDate.Value.Date < startDate.Value.Date)
        {
            throw new ArgumentException(
                "EndDate cannot be earlier than StartDate.");
        }
    }

    private static void ValidateAmounts(
        decimal? estimatedAmount,
        decimal? finalAmount)
    {
        if (estimatedAmount < 0 || finalAmount < 0)
            throw new ArgumentException("Amounts cannot be negative.");
    }

    private static void ValidateStatus(string status)
    {
        string[] allowedStatuses =
        {
            "Pending",
            "InProgress",
            "In Progress",
            "On Hold",
            "Completed",
            "Cancelled"
        };

        if (!allowedStatuses.Contains(
            status?.Trim(),
            StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid Status. Allowed: Pending, InProgress, Completed, Cancelled.");
        }
    }

    private static ProjectResponseDto MapToDto(Project project)
    {
        return new ProjectResponseDto
        {
            ProjectId = project.ProjectId,
            ClientId = project.ClientId,
            ServiceId = project.ServiceId,
            LocationId = project.LocationId,
            ProjectName = project.ProjectName,
            ImageUrl = project.ImageUrl,
            Description = project.Description,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Status = project.Status,
            EstimatedAmount = project.EstimatedAmount,
            FinalAmount = project.FinalAmount,
            IsActive = project.IsActive,
            IsDeleted = project.IsDeleted,
            CreatedAt = project.CreatedAt,
            UpdatedAt = project.UpdatedAt
        };
    }
}   