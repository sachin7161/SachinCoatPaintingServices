using System.ComponentModel.DataAnnotations.Schema;

namespace SachinCoat.Domain.Entities;

[Table("MediaFiles")]
public class MediaFile
{
    public int MediaFileId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileUrl { get; set; } = string.Empty;

    public string? FileType { get; set; }

    public long? FileSize { get; set; }

    public DateTime UploadedAt { get; set; }

    [Column("UpdateAt")]
    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; } = true;
}