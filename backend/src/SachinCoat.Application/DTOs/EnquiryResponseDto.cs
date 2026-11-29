namespace SachinCoat.Application.DTOs;

public class EnquiryResponseDto
{
    public int EnquiryId { get; set; }

    public int? ClientId { get; set; }

    public int? ServiceId { get; set; }

    public int? LocationId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Message { get; set; }

    public string Status { get; set; } = "New";

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}