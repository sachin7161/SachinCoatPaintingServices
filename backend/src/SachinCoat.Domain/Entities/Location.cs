using System.ComponentModel.DataAnnotations.Schema;

namespace SachinCoat.Domain.Entities;

public class Location
{
    public int LocationId { get; set; }

    [Column("Address")]
    public string AddressLine { get; set; } = string.Empty;

    public int CityId { get; set; }

    public int? AreaId { get; set; }

    public int? PincodeId { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? GoogleMapsUrl { get; set; }

    public decimal? LocationAccuracy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}