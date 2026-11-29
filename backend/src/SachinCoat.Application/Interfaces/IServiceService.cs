using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IServiceService
{
    Task<IEnumerable<ServiceResponseDto>> GetAllAsync();

    Task<ServiceResponseDto?> GetByIdAsync(int id);

    Task<ServiceResponseDto?> CreateAsync(ServiceCreateDto dto);

    Task<ServiceResponseDto?> UpdateAsync(int id, ServiceUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}