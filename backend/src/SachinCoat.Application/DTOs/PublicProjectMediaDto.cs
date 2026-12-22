namespace SachinCoat.Application.DTOs;

public sealed class PublicProjectMediaDto
{
    public int ProjectId { get; set; }

    public string? MediaType { get; set; }

    public string? Caption { get; set; }

    public int DisplayOrder { get; set; }

    public string? FileUrl { get; set; }
}
