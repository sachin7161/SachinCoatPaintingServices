using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IWorkerServiceAreaService
{
    Task<List<WorkerServiceAreaResponseDto>> GetAllAsync();

    Task<List<WorkerServiceAreaResponseDto>> GetActiveAsync();

    Task<List<WorkerServiceAreaResponseDto>> GetByWorkerIdAsync(int workerId);

    Task<WorkerServiceAreaResponseDto?> GetByIdAsync(int id);

    Task<WorkerServiceAreaResponseDto> CreateAsync(
        WorkerServiceAreaCreateDto dto);

    Task<WorkerServiceAreaResponseDto?> UpdateAsync(
        int id,
        WorkerServiceAreaUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}