using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class ProjectCreateDto
{
    [Required]
    public int ClientId { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [Required]
    public int LocationId { get; set; }

    [Required]
    [MaxLength(200)]
    public string ProjectName { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public decimal? EstimatedAmount { get; set; }

    public decimal? FinalAmount { get; set; }

    public bool IsActive { get; set; } = true;
}