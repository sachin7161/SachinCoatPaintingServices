using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SachinCoat.Domain.Entities;

public class WorkerLocationLog
{
    public long WorkerLocationLogId { get; set; }

    [Required]
    public int WorkerId { get; set; }

    [Range(-90, 90)]
    public decimal Latitude { get; set; }

    [Range(-180, 180)]
    public decimal Longitude { get; set; }

    public decimal? AccuracyMeters { get; set; }

    public DateTime RecordedAt { get; set; }

    [Column("UpdatedAT")]
    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }
}