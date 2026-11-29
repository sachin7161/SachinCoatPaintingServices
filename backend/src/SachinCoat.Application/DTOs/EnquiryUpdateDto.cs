using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Application.DTOs;

public class EnquiryUpdateDto
{
    public int? ClientId { get; set; }

    public int? ServiceId { get; set; }

    public int? LocationId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress]
    [MaxLength(200)]
    public string? Email { get; set; }

    public string? Message { get; set; }

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "New";
}