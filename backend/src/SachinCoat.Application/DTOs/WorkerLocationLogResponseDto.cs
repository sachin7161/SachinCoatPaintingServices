namespace SachinCoat.Application.DTOs;

public class WorkerLocationLogResponseDto
{
    public long WorkerLocationLogId { get; set; }

    public int WorkerId { get; set; }

    public string? WorkerName { get; set; }

    public string? WorkerPhone { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public decimal? AccuracyMeters { get; set; }

    public DateTime RecordedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }
}