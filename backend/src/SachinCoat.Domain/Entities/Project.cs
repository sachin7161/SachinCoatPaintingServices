using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SachinCoat.Domain.Entities;

public class Project
{
    [Key]
    public int ProjectId { get; set; }

    [Required]
    public int ClientId { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [Required]
    public int LocationId { get; set; }

    [Required]
    [MaxLength(200)]
    public string ProjectName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    [Column(TypeName = "decimal(18,2)")]
    public decimal? EstimatedAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? FinalAmount { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}