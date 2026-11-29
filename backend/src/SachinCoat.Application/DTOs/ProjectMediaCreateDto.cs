using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class ProjectMediaCreateDto
{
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
}