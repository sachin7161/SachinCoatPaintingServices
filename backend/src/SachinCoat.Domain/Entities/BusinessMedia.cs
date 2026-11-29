using System.ComponentModel.DataAnnotations;

namespace SachinCoat.Domain.Entities;

public class BusinessMedia
{
    [Key]
    public int BusinessMediaId { get; set; }

    public int BusinessProfileId { get; set; }

    public int MediaFileId { get; set; }

    public string? MediaType { get; set; }

    public string? Caption { get; set; }

    public int DisplayOrder { get; set; } = 0;

    public bool IsFeatured { get; set; } = false;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}