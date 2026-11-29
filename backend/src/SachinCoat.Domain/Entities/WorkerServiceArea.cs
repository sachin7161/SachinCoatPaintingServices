using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Domain.Entities;

public class WorkerServiceArea
{
    public int WorkerServiceAreaId { get; set; }

    [Required]
    public int WorkerId { get; set; }

    [Required]
    public int CityId { get; set; }

    public int? AreaId { get; set; }

    public int? PincodeId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}