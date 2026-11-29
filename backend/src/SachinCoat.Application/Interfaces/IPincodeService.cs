using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IPincodeService
{
    Task<IEnumerable<PincodeResponseDto>> GetAllAsync();

    Task<PincodeResponseDto?> GetByIdAsync(int id);

    Task<PincodeResponseDto> CreateAsync(PincodeCreateDto dto);

    Task<bool> UpdateAsync(int id, PincodeUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}