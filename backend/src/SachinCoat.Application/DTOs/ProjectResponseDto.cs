namespace SachinCoat.Application.DTOs;

public class ProjectResponseDto
{
    public int ProjectId { get; set; }

    public int ClientId { get; set; }

    public int ServiceId { get; set; }

    public int LocationId { get; set; }

    public string ProjectName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public decimal? EstimatedAmount { get; set; }

    public decimal? FinalAmount { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}