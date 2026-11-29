using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IBusinessMediaService
{
    Task<IEnumerable<BusinessMediaResponseDto>> GetAllAsync();

    Task<IEnumerable<BusinessMediaResponseDto>> GetByBusinessProfileIdAsync(int businessProfileId);

    Task<BusinessMediaResponseDto?> GetByIdAsync(int id);

    Task<BusinessMediaResponseDto?> CreateAsync(BusinessMediaCreateDto dto);

    Task<BusinessMediaResponseDto?> UpdateAsync(int id, BusinessMediaUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}