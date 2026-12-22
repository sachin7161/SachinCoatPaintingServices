namespace SachinCoat.Application.DTOs;

public sealed class PublicProjectDto
{
    public int ProjectId { get; set; }

    public string ProjectName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public string Status { get; set; } = string.Empty;
}
