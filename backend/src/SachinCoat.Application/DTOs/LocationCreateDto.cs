namespace SachinCoat.Application.DTOs;

public class LocationCreateDto
{
    public string AddressLine { get; set; } = string.Empty;

    public int CityId { get; set; }

    public int? AreaId { get; set; }

    public int? PincodeId { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? GoogleMapsUrl { get; set; }

    public decimal? LocationAccuracy { get; set; }
}