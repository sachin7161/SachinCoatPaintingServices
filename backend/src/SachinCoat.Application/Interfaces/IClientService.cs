using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IClientService
{
    Task<IEnumerable<ClientResponseDto>> GetAllAsync();

    Task<ClientResponseDto?> GetByIdAsync(int id);

    Task<ClientResponseDto?> CreateAsync(ClientCreateDto dto);

    Task<ClientResponseDto?> UpdateAsync(int id, ClientUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}