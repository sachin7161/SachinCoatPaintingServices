using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class WorkerLocationLogCreateDto
{
    [Required]
    public int WorkerId { get; set; }

    [Range(typeof(decimal), "-90", "90")]
    public decimal Latitude { get; set; }

    [Range(typeof(decimal), "-180", "180")]
    public decimal Longitude { get; set; }

    [Range(typeof(decimal), "0", "99999999")]
    public decimal? AccuracyMeters { get; set; }

    public DateTime? RecordedAt { get; set; }

    public bool IsActive { get; set; } = true;
}