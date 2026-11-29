using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class TestimonialUpdateDto
{
    public int? ClientId { get; set; }

    [MaxLength(150)]
    public string? ClientName { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Review { get; set; } = string.Empty;

    public bool IsApproved { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; }
}