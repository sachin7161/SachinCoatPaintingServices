namespace SachinCoat.Application.DTOs;

public class TestimonialResponseDto
{
    public int TestimonialId { get; set; }

    public int? ClientId { get; set; }

    public string ClientName { get; set; } = string.Empty;

    public int? Rating { get; set; }

    public string Review { get; set; } = string.Empty;

    public bool IsApproved { get; set; }

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}