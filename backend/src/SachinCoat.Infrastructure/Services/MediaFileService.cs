using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SachinCoat.Application.DTOs;
using SachinCoat.Application.Interfaces;
using SachinCoat.Domain.Entities;
using SachinCoat.Infrastructure.Persistence.Seeder;

namespace SachinCoat.Infrastructure.Services;

public class MediaFileService : IMediaFileService
{
    private readonly SachinCoatDbContext _context;
    private readonly IWebHostEnvironment _environment;

    private const long MaxFileSize = 20 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".gif",
            ".webp",
            ".mp4",
            ".webm",
            ".pdf",
            ".mp3"
        };

    public MediaFileService(
        SachinCoatDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    private string GetUploadDirectory()
    {
        if (string.IsNullOrWhiteSpace(_environment.WebRootPath))
            throw new InvalidOperationException("WebRootPath is not configured.");

        var directory = Path.Combine(
            _environment.WebRootPath,
            "MediaFiles");

        Directory.CreateDirectory(directory);

        return directory;
    }

    private void ValidateFile(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Please select a file.");

        if (file.Length > MaxFileSize)
            throw new ArgumentException("Maximum file size allowed is 20 MB.");

        var extension = Path.GetExtension(file.FileName);

        if (string.IsNullOrWhiteSpace(extension) ||
            !AllowedExtensions.Contains(extension))
        {
            throw new ArgumentException(
                "File type not allowed. Allowed: JPG, JPEG, PNG, GIF, WEBP, MP4, WEBM, PDF, MP3.");
        }
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        ValidateFile(file);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        var uniqueFileName = $"{Guid.NewGuid():N}{extension}";

        var filePath = Path.Combine(
            GetUploadDirectory(),
            uniqueFileName);

        await using var stream = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);

        await file.CopyToAsync(stream);

        return uniqueFileName;
    }

    private void DeletePhysicalFile(string? fileUrl)
    {
        if (string.IsNullOrWhiteSpace(fileUrl))
            return;

        var fileName = Path.GetFileName(fileUrl);

        if (string.IsNullOrWhiteSpace(fileName))
            return;

        var filePath = Path.Combine(GetUploadDirectory(), fileName);

        if (File.Exists(filePath))
            File.Delete(filePath);
    }

    private static MediaFileResponseDto MapToDto(MediaFile file)
    {
        return new MediaFileResponseDto
        {
            MediaFileId = file.MediaFileId,
            FileName = file.FileName,
            FileUrl = file.FileUrl,
            FileType = file.FileType,
            FileSize = file.FileSize,
            UploadedAt = file.UploadedAt,
            UpdatedAt = file.UpdatedAt,
            IsActive = file.IsActive
        };
    }

    public async Task<IEnumerable<MediaFileResponseDto>> GetAllAsync()
    {
        return await _context.MediaFiles
            .AsNoTracking()
            .Where(f => f.IsActive)
            .OrderByDescending(f => f.UploadedAt)
            .Select(f => new MediaFileResponseDto
            {
                MediaFileId = f.MediaFileId,
                FileName = f.FileName,
                FileUrl = f.FileUrl,
                FileType = f.FileType,
                FileSize = f.FileSize,
                UploadedAt = f.UploadedAt,
                UpdatedAt = f.UpdatedAt,
                IsActive = f.IsActive
            })
            .ToListAsync();
    }

    public async Task<MediaFileResponseDto?> GetByIdAsync(int id)
    {
        var file = await _context.MediaFiles
            .AsNoTracking()
            .FirstOrDefaultAsync(f =>
                f.MediaFileId == id && f.IsActive);

        if (file == null)
            return null;

        return MapToDto(file);
    }

    public async Task<MediaFileResponseDto> CreateAsync(
        MediaFileCreateDto dto)
    {
        return await CreateAsync(dto, null);
    }

    public async Task<MediaFileResponseDto> CreateProjectImageAsync(
        IFormFile file)
    {
        await ValidateProjectImageAsync(file);

        var contentType = Path.GetExtension(file.FileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => throw new ArgumentException(
                "Project images must be JPG, JPEG, PNG or WEBP.")
        };

        return await CreateAsync(
            new MediaFileCreateDto { File = file },
            contentType);
    }

    private async Task<MediaFileResponseDto> CreateAsync(
        MediaFileCreateDto dto,
        string? contentType)
    {
        ValidateFile(dto.File);

        var uniqueFileName = await SaveFileAsync(dto.File);

        try
        {
            var mediaFile = new MediaFile
            {
                FileName = Path.GetFileName(dto.File.FileName),
                FileUrl = $"/MediaFiles/{uniqueFileName}",
                FileType = contentType ?? dto.File.ContentType,
                FileSize = dto.File.Length,
                UploadedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.MediaFiles.Add(mediaFile);

            await _context.SaveChangesAsync();

            return MapToDto(mediaFile);
        }
        catch
        {
            DeletePhysicalFile($"/MediaFiles/{uniqueFileName}");
            throw;
        }
    }

    private static async Task ValidateProjectImageAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Please select a project image.");

        if (file.Length > MaxFileSize)
            throw new ArgumentException("Maximum project image size allowed is 20 MB.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp"))
            throw new ArgumentException(
                "Project images must be JPG, JPEG, PNG or WEBP.");

        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var bytesRead = await stream.ReadAsync(header.AsMemory());

        var validSignature = extension switch
        {
            ".jpg" or ".jpeg" => bytesRead >= 3 &&
                header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8 &&
                header[0] == 0x89 && header[1] == 0x50 &&
                header[2] == 0x4E && header[3] == 0x47 &&
                header[4] == 0x0D && header[5] == 0x0A &&
                header[6] == 0x1A && header[7] == 0x0A,
            ".webp" => bytesRead >= 12 &&
                header[0] == (byte)'R' && header[1] == (byte)'I' &&
                header[2] == (byte)'F' && header[3] == (byte)'F' &&
                header[8] == (byte)'W' && header[9] == (byte)'E' &&
                header[10] == (byte)'B' && header[11] == (byte)'P',
            _ => false
        };

        if (!validSignature)
            throw new ArgumentException(
                "The selected file is not a valid JPG, PNG or WEBP image.");
    }

    public async Task<bool> UpdateAsync(
        int id,
        MediaFileUpdateDto dto)
    {
        var mediaFile = await _context.MediaFiles
            .FirstOrDefaultAsync(f =>
                f.MediaFileId == id && f.IsActive);

        if (mediaFile == null)
            return false;

        if (dto.File == null)
            return true;

        ValidateFile(dto.File);

        var oldFileUrl = mediaFile.FileUrl;

        var uniqueFileName = await SaveFileAsync(dto.File);

        try
        {
            mediaFile.FileName = Path.GetFileName(dto.File.FileName);
            mediaFile.FileUrl = $"/MediaFiles/{uniqueFileName}";
            mediaFile.FileType = dto.File.ContentType;
            mediaFile.FileSize = dto.File.Length;
            mediaFile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Delete old physical file only after successful DB update.
            DeletePhysicalFile(oldFileUrl);

            return true;
        }
        catch
        {
            DeletePhysicalFile($"/MediaFiles/{uniqueFileName}");
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var mediaFile = await _context.MediaFiles
            .FirstOrDefaultAsync(f =>
                f.MediaFileId == id && f.IsActive);

        if (mediaFile == null)
            return false;

        // Soft Delete
        mediaFile.IsActive = false;
        mediaFile.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Physical file is retained for recovery.
        return true;
    }
}