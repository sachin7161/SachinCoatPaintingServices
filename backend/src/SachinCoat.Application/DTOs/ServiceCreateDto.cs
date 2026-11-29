using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class ServiceCreateDto
{
    [Required]
    [MaxLength(150)]
    public string ServiceName { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}