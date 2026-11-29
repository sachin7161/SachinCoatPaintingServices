namespace SachinCoat.Application.DTOs;

public class WorkerServiceAreaResponseDto
{
    public int WorkerServiceAreaId { get; set; }

    public int WorkerId { get; set; }

    public string? WorkerName { get; set; }

    public int CityId { get; set; }

    public int? AreaId { get; set; }

    public int? PincodeId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}