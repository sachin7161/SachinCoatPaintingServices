namespace SachinCoat.Application.DTOs;

public class PincodeCreateDto
{
    public int CityId { get; set; }

    public int? AreaId { get; set; }

    public string PincodeValue { get; set; } = string.Empty;
}