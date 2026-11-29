namespace SachinCoat.Domain.Entities;

public class Pincode
{
    public int PincodeId { get; set; }

    public int CityId { get; set; }

    public int? AreaId { get; set; }

    public string PincodeValue { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}