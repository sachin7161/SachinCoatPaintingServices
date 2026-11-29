using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SachinCoat.Domain.Entities;

public class Testimonial
{
    [Key]
    public int TestimonialId { get; set; }

    public int? ClientId { get; set; }

    [Required]
    [MaxLength(150)]
    public string ClientName { get; set; } = string.Empty;

    [Range(1, 5)]
    public int? Rating { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Review { get; set; } = string.Empty;

    public bool IsApproved { get; set; } = false;

    public bool IsFeatured { get; set; } = false;

    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    public DateTime CreatedAt { get; set; }

    [Column("UpdateAt")]
    public DateTime? UpdatedAt { get; set; }
}