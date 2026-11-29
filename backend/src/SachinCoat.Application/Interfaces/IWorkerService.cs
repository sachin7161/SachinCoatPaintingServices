using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IWorkerService
{
    Task<IEnumerable<WorkerResponseDto>> GetAllAsync();

    Task<IEnumerable<WorkerResponseDto>> GetAvailableAsync();

    Task<WorkerResponseDto?> GetByIdAsync(int id);

    Task<WorkerResponseDto> CreateAsync(WorkerCreateDto dto);

    Task<WorkerResponseDto?> UpdateAsync(
        int id,
        WorkerUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}