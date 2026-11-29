using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IBusinessProfileService
{
    Task<IEnumerable<BusinessProfileResponseDto>> GetAllAsync();

    Task<BusinessProfileResponseDto?> GetByIdAsync(int id);

    Task<BusinessProfileResponseDto> CreateAsync(BusinessProfileCreateDto dto);

    Task<bool> UpdateAsync(int id, BusinessProfileUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}