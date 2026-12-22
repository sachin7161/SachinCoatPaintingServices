namespace SachinCoat.Application.DTOs;

public class LocationResponseDto
{
    public int LocationId { get; set; }

    public string AddressLine { get; set; } = string.Empty;

    public int CityId { get; set; }

    public string CityName { get; set; } = string.Empty;

    public int? AreaId { get; set; }

    public string AreaName { get; set; } = string.Empty;

    public int? PincodeId { get; set; }

    public string PincodeValue { get; set; } = string.Empty;

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? GoogleMapsUrl { get; set; }

    public decimal? LocationAccuracy { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}