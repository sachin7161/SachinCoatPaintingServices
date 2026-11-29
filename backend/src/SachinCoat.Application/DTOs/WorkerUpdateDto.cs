using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class WorkerUpdateDto
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(300)]
    public string? Specialization { get; set; }

    [Range(0, 100)]
    public int? ExperienceYears { get; set; }

    public bool IsAvailable { get; set; }

    public bool IsActive { get; set; }
}