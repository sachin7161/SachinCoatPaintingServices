using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IProjectMediaService
{
    Task<IEnumerable<ProjectMediaResponseDto>> GetAllAsync();

    Task<IEnumerable<PublicProjectMediaDto>> GetPublicGalleryAsync();

    Task<IEnumerable<ProjectMediaResponseDto>> GetByProjectIdAsync(int projectId);

    Task<ProjectMediaResponseDto?> GetByIdAsync(int id);

    Task<ProjectMediaResponseDto> CreateAsync(ProjectMediaCreateDto dto);

    Task<ProjectMediaResponseDto?> UpdateAsync(
        int id,
        ProjectMediaUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}