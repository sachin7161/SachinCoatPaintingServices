using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class ProjectMediaService : IProjectMediaService
{
    private readonly SachinCoatDbContext _context;

    public ProjectMediaService(SachinCoatDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProjectMediaResponseDto>> GetAllAsync()
    {
        return await GetMediaQuery()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<PublicProjectMediaDto>> GetPublicGalleryAsync()
    {
        return await (
            from projectMedia in _context.ProjectMedia.AsNoTracking()
            join mediaFile in _context.MediaFiles.AsNoTracking()
                on projectMedia.MediaFileId equals mediaFile.MediaFileId
            join project in _context.Projects.AsNoTracking()
                on projectMedia.ProjectId equals project.ProjectId
            where !projectMedia.IsDeleted &&
                  mediaFile.IsActive &&
                  project.IsActive &&
                  !project.IsDeleted
            orderby projectMedia.DisplayOrder, projectMedia.CreatedAt descending
            select new PublicProjectMediaDto
            {
                ProjectId = projectMedia.ProjectId,
                MediaType = projectMedia.MediaType,
                Caption = projectMedia.Caption,
                DisplayOrder = projectMedia.DisplayOrder,
                FileUrl = mediaFile.FileUrl
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectMediaResponseDto>> GetByProjectIdAsync(
        int projectId)
    {
        return await GetMediaQuery()
            .Where(x => x.ProjectId == projectId && !x.IsDeleted)
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public async Task<ProjectMediaResponseDto?> GetByIdAsync(int id)
    {
        return await GetMediaQuery()
            .FirstOrDefaultAsync(x =>
                x.ProjectMediaId == id && !x.IsDeleted);
    }

    public async Task<ProjectMediaResponseDto> CreateAsync(
        ProjectMediaCreateDto dto)
    {
        await ValidateReferencesAsync(dto.ProjectId, dto.MediaFileId);

        var duplicateExists = await _context.ProjectMedia
            .AnyAsync(x =>
                x.ProjectId == dto.ProjectId &&
                x.MediaFileId == dto.MediaFileId &&
                !x.IsDeleted);

        if (duplicateExists)
            throw new ArgumentException(
                "This media file is already assigned to this project.");

        if (dto.IsFeatured)
        {
            await ResetFeaturedMediaAsync(dto.ProjectId);
        }

        var projectMedia = new ProjectMedia
        {
            ProjectId = dto.ProjectId,
            MediaFileId = dto.MediaFileId,
            MediaType = dto.MediaType?.Trim(),
            Caption = dto.Caption?.Trim(),
            DisplayOrder = dto.DisplayOrder,
            IsFeatured = dto.IsFeatured,
            IsDeleted = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.ProjectMedia.Add(projectMedia);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(projectMedia.ProjectMediaId))!;
    }

    public async Task<ProjectMediaResponseDto?> UpdateAsync(
        int id,
        ProjectMediaUpdateDto dto)
    {
        var projectMedia = await _context.ProjectMedia
            .FirstOrDefaultAsync(x =>
                x.ProjectMediaId == id && !x.IsDeleted);

        if (projectMedia == null)
            return null;

        await ValidateReferencesAsync(dto.ProjectId, dto.MediaFileId);

        var duplicateExists = await _context.ProjectMedia
            .AnyAsync(x =>
                x.ProjectMediaId != id &&
                x.ProjectId == dto.ProjectId &&
                x.MediaFileId == dto.MediaFileId &&
                !x.IsDeleted);

        if (duplicateExists)
            throw new ArgumentException(
                "This media file is already assigned to this project.");

        if (dto.IsFeatured)
        {
            await ResetFeaturedMediaAsync(dto.ProjectId);
        }

        projectMedia.ProjectId = dto.ProjectId;
        projectMedia.MediaFileId = dto.MediaFileId;
        projectMedia.MediaType = dto.MediaType?.Trim();
        projectMedia.Caption = dto.Caption?.Trim();
        projectMedia.DisplayOrder = dto.DisplayOrder;
        projectMedia.IsFeatured = dto.IsFeatured;
        projectMedia.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var projectMedia = await _context.ProjectMedia
            .FirstOrDefaultAsync(x =>
                x.ProjectMediaId == id && !x.IsDeleted);

        if (projectMedia == null)
            return false;

        projectMedia.IsDeleted = true;
        projectMedia.IsFeatured = false;
        projectMedia.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    private async Task ValidateReferencesAsync(
        int projectId,
        int mediaFileId)
    {
        var projectExists = await _context.Projects
            .AnyAsync(x =>
                x.ProjectId == projectId &&
                !x.IsDeleted &&
                x.IsActive);

        if (!projectExists)
            throw new ArgumentException(
                "Invalid, inactive, or deleted ProjectId.");

        var mediaExists = await _context.MediaFiles
            .AnyAsync(x =>
                x.MediaFileId == mediaFileId &&
                x.IsActive);

        if (!mediaExists)
            throw new ArgumentException(
                "Invalid or inactive MediaFileId.");
    }

    private async Task ResetFeaturedMediaAsync(int projectId)
    {
        var featuredMedia = await _context.ProjectMedia
            .Where(x =>
                x.ProjectId == projectId &&
                x.IsFeatured &&
                !x.IsDeleted)
            .ToListAsync();

        foreach (var item in featuredMedia)
        {
            item.IsFeatured = false;
            item.UpdatedAt = DateTime.UtcNow;
        }
    }

    private IQueryable<ProjectMediaResponseDto> GetMediaQuery()
    {
        return
            from projectMedia in _context.ProjectMedia.AsNoTracking()
            join mediaFile in _context.MediaFiles.AsNoTracking()
                on projectMedia.MediaFileId equals mediaFile.MediaFileId
            select new ProjectMediaResponseDto
            {
                ProjectMediaId = projectMedia.ProjectMediaId,
                ProjectId = projectMedia.ProjectId,
                MediaFileId = projectMedia.MediaFileId,
                MediaType = projectMedia.MediaType,
                Caption = projectMedia.Caption,
                DisplayOrder = projectMedia.DisplayOrder,
                IsFeatured = projectMedia.IsFeatured,
                IsDeleted = projectMedia.IsDeleted,
                FileName = mediaFile.FileName,
                FileUrl = mediaFile.FileUrl,
                FileType = mediaFile.FileType,
                FileSize = mediaFile.FileSize,
                CreatedAt = projectMedia.CreatedAt,
                UpdatedAt = projectMedia.UpdatedAt
            };
    }
}