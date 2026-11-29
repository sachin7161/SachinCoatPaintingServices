using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IMediaFileService
{
    Task<IEnumerable<MediaFileResponseDto>> GetAllAsync();

    Task<MediaFileResponseDto?> GetByIdAsync(int id);

    Task<MediaFileResponseDto> CreateAsync(MediaFileCreateDto dto);

    Task<bool> UpdateAsync(int id, MediaFileUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}