using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class WorkerServiceAreaCreateDto
{
    [Required]
    public int WorkerId { get; set; }

    [Required]
    public int CityId { get; set; }

    public int? AreaId { get; set; }

    public int? PincodeId { get; set; }

    public bool IsActive { get; set; } = true;
}