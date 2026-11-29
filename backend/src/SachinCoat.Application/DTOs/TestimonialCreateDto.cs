using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class TestimonialCreateDto
{
    public int? ClientId { get; set; }

    [MaxLength(150)]
    public string? ClientName { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Review { get; set; } = string.Empty;

    public bool IsFeatured { get; set; } = false;

    public bool IsActive { get; set; } = true;
}