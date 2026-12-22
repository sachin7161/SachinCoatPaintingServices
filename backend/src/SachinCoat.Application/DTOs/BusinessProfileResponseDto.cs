namespace SachinCoat.Application.DTOs;

public class BusinessProfileResponseDto
{
    public int BusinessProfileId { get; set; }

    public string BusinessName { get; set; } = string.Empty;

    public string? Tagline { get; set; }

    public string? Phone { get; set; }

    public string? WhatsApp { get; set; }

    public string? Email { get; set; }

    public int? LocationId { get; set; }

    public string? Address { get; set; }

    public string? About { get; set; }

    public string? Website { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}