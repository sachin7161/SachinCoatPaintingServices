using System.ComponentModel.DataAnnotations.Schema;

namespace SachinCoat.Domain.Entities;

[Table("BusinessProfiles")]
public class BusinessProfile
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

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}