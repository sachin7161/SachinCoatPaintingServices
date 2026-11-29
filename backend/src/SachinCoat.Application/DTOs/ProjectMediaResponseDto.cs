namespace SachinCoat.Application.DTOs;

public class ProjectMediaResponseDto
{
    public int ProjectMediaId { get; set; }

    public int ProjectId { get; set; }

    public int MediaFileId { get; set; }

    public string? MediaType { get; set; }

    public string? Caption { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsDeleted { get; set; }

    public string? FileName { get; set; }

    public string? FileUrl { get; set; }

    public string? FileType { get; set; }

    public long? FileSize { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}