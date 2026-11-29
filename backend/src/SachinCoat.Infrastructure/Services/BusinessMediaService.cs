using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class BusinessMediaService : IBusinessMediaService
{
    private readonly SachinCoatDbContext _context;

    public BusinessMediaService(SachinCoatDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<IEnumerable<BusinessMediaResponseDto>> GetAllAsync()
    {
        return await GetMediaQuery()
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    // GET BY BUSINESS PROFILE ID
    public async Task<IEnumerable<BusinessMediaResponseDto>> GetByBusinessProfileIdAsync(
        int businessProfileId)
    {
        return await GetMediaQuery()
            .Where(x => x.BusinessProfileId == businessProfileId)
            .OrderBy(x => x.DisplayOrder)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    // GET BY ID
    public async Task<BusinessMediaResponseDto?> GetByIdAsync(int id)
    {
        return await GetMediaQuery()
            .FirstOrDefaultAsync(x => x.BusinessMediaId == id);
    }

    // CREATE
    public async Task<BusinessMediaResponseDto?> CreateAsync(
        BusinessMediaCreateDto dto)
    {
        // Validate Business Profile
        var businessExists = await _context.BusinessProfiles
            .AnyAsync(x =>
                x.BusinessProfileId == dto.BusinessProfileId &&
                x.IsActive &&
                !x.IsDeleted);

        if (!businessExists)
            return null;

        // Validate Media File
        var mediaFile = await _context.MediaFiles
            .FirstOrDefaultAsync(x =>
                x.MediaFileId == dto.MediaFileId &&
                x.IsActive);

        if (mediaFile == null)
            return null;

        // Avoid duplicate linking of the same file to the same business
        var alreadyExists = await _context.BusinessMedia
            .AnyAsync(x =>
                x.BusinessProfileId == dto.BusinessProfileId &&
                x.MediaFileId == dto.MediaFileId);

        if (alreadyExists)
            throw new InvalidOperationException(
                "This media file is already linked to this business.");

        // If this media is featured, remove featured status from others
        if (dto.IsFeatured)
        {
            var featuredItems = await _context.BusinessMedia
                .Where(x =>
                    x.BusinessProfileId == dto.BusinessProfileId &&
                    x.IsFeatured)
                .ToListAsync();

            foreach (var item in featuredItems)
            {
                item.IsFeatured = false;
                item.UpdatedAt = DateTime.UtcNow;
            }
        }

        var businessMedia = new BusinessMedia
        {
            BusinessProfileId = dto.BusinessProfileId,
            MediaFileId = dto.MediaFileId,
            MediaType = dto.MediaType,
            Caption = dto.Caption,
            DisplayOrder = dto.DisplayOrder,
            IsFeatured = dto.IsFeatured,
            CreatedAt = DateTime.UtcNow
        };

        _context.BusinessMedia.Add(businessMedia);

        await _context.SaveChangesAsync();

        return await GetByIdAsync(businessMedia.BusinessMediaId);
    }

    // UPDATE
    public async Task<BusinessMediaResponseDto?> UpdateAsync(
        int id,
        BusinessMediaUpdateDto dto)
    {
        var businessMedia = await _context.BusinessMedia
            .FirstOrDefaultAsync(x => x.BusinessMediaId == id);

        if (businessMedia == null)
            return null;

        // Validate Business Profile
        var businessExists = await _context.BusinessProfiles
            .AnyAsync(x =>
                x.BusinessProfileId == dto.BusinessProfileId &&
                x.IsActive &&
                !x.IsDeleted);

        if (!businessExists)
            return null;

        // Validate Media File
        var mediaFileExists = await _context.MediaFiles
            .AnyAsync(x =>
                x.MediaFileId == dto.MediaFileId &&
                x.IsActive);

        if (!mediaFileExists)
            return null;

        // Avoid duplicate linking
        var duplicateExists = await _context.BusinessMedia
            .AnyAsync(x =>
                x.BusinessMediaId != id &&
                x.BusinessProfileId == dto.BusinessProfileId &&
                x.MediaFileId == dto.MediaFileId);

        if (duplicateExists)
            throw new InvalidOperationException(
                "This media file is already linked to this business.");

        // If featured, remove featured status from other media of same business
        if (dto.IsFeatured)
        {
            var featuredItems = await _context.BusinessMedia
                .Where(x =>
                    x.BusinessProfileId == dto.BusinessProfileId &&
                    x.BusinessMediaId != id &&
                    x.IsFeatured)
                .ToListAsync();

            foreach (var item in featuredItems)
            {
                item.IsFeatured = false;
                item.UpdatedAt = DateTime.UtcNow;
            }
        }

        businessMedia.BusinessProfileId = dto.BusinessProfileId;
        businessMedia.MediaFileId = dto.MediaFileId;
        businessMedia.MediaType = dto.MediaType;
        businessMedia.Caption = dto.Caption;
        businessMedia.DisplayOrder = dto.DisplayOrder;
        businessMedia.IsFeatured = dto.IsFeatured;
        businessMedia.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    // DELETE
    public async Task<bool> DeleteAsync(int id)
    {
        var businessMedia = await _context.BusinessMedia
            .FirstOrDefaultAsync(x => x.BusinessMediaId == id);

        if (businessMedia == null)
            return false;

        // Delete only the BusinessMedia link.
        // Actual MediaFiles record and physical file remain untouched.
        _context.BusinessMedia.Remove(businessMedia);

        await _context.SaveChangesAsync();

        return true;
    }

    // Common query for response mapping
    private IQueryable<BusinessMediaResponseDto> GetMediaQuery()
    {
        return from bm in _context.BusinessMedia
               join mf in _context.MediaFiles
                   on bm.MediaFileId equals mf.MediaFileId
               select new BusinessMediaResponseDto
               {
                   BusinessMediaId = bm.BusinessMediaId,
                   BusinessProfileId = bm.BusinessProfileId,
                   MediaFileId = bm.MediaFileId,

                   FileName = mf.FileName,
                   FileUrl = mf.FileUrl,
                   FileType = mf.FileType,
                   FileSize = mf.FileSize,

                   MediaType = bm.MediaType,
                   Caption = bm.Caption,
                   DisplayOrder = bm.DisplayOrder,
                   IsFeatured = bm.IsFeatured,

                   CreatedAt = bm.CreatedAt,
                   UpdatedAt = bm.UpdatedAt
               };
    }
}