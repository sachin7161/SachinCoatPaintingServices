using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface IEnquiryService
{
    Task<IEnumerable<EnquiryResponseDto>> GetAllAsync();

    Task<EnquiryResponseDto?> GetByIdAsync(int id);

    Task<EnquiryResponseDto?> CreateAsync(EnquiryCreateDto dto);

    Task<EnquiryResponseDto?> UpdateAsync(int id, EnquiryUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}