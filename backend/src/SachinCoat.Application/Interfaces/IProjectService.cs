using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponseDto>> GetAllAsync();

    Task<IEnumerable<PublicProjectDto>> GetPublicPortfolioAsync();

    Task<ProjectResponseDto?> GetByIdAsync(int id);

    Task<ProjectResponseDto> CreateAsync(ProjectCreateDto dto);

    Task<ProjectResponseDto?> UpdateAsync(int id, ProjectUpdateDto dto);

    Task<ProjectResponseDto?> UpdateImageAsync(int id, string imageUrl);

    Task<bool> DeleteAsync(int id);
}