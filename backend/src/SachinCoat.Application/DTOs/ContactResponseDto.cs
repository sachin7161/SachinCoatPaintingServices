namespace SachinCoat.Application.DTOs;

public class ContactResponseDto
{
    public int ContactId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Subject { get; set; }

    public string Message { get; set; } = string.Empty;

    public string Status { get; set; } = "New";

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}