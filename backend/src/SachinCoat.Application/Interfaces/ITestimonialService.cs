using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces;

public interface ITestimonialService
{
    Task<IEnumerable<TestimonialResponseDto>> GetAllAsync();

    Task<IEnumerable<TestimonialResponseDto>> GetApprovedAsync();

    Task<TestimonialResponseDto?> GetByIdAsync(int id);

    Task<TestimonialResponseDto> CreateAsync(TestimonialCreateDto dto);

    Task<TestimonialResponseDto?> UpdateAsync(
        int id,
        TestimonialUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}