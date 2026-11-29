using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IWorkerLocationLogService
{
    Task<List<WorkerLocationLogResponseDto>> GetAllAsync();

    Task<List<WorkerLocationLogResponseDto>> GetActiveAsync();

    Task<List<WorkerLocationLogResponseDto>> GetByWorkerIdAsync(int workerId);

    Task<WorkerLocationLogResponseDto?> GetByIdAsync(long id);

    Task<WorkerLocationLogResponseDto> CreateAsync(
        WorkerLocationLogCreateDto dto);

    Task<WorkerLocationLogResponseDto?> UpdateAsync(
        long id,
        WorkerLocationLogUpdateDto dto);

    Task<bool> DeleteAsync(long id);
}