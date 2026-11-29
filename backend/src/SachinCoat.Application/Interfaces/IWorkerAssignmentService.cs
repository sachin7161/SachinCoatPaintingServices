using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IWorkerAssignmentService
{
    Task<List<WorkerAssignmentResponseDto>> GetAllAsync();

    Task<List<WorkerAssignmentResponseDto>> GetActiveAsync();

    Task<WorkerAssignmentResponseDto?> GetByIdAsync(int id);

    Task<WorkerAssignmentResponseDto> CreateAsync(
        WorkerAssignmentCreateDto dto);

    Task<WorkerAssignmentResponseDto?> UpdateAsync(
        int id,
        WorkerAssignmentUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}