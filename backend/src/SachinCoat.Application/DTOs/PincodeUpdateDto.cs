namespace SachinCoat.Application.DTOs;

public class PincodeUpdateDto
{
    public int CityId { get; set; }

    public int? AreaId { get; set; }

    public string PincodeValue { get; set; } = string.Empty;
}