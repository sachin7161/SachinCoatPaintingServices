using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Domain.Entities;

public class ProjectMedia
{
    [Key]
    public int ProjectMediaId { get; set; }

    [Required]
    public int ProjectId { get; set; }

    [Required]
    public int MediaFileId { get; set; }

    [MaxLength(50)]
    public string? MediaType { get; set; }

    [MaxLength(500)]
    public string? Caption { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public bool IsFeatured { get; set; } = false;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}