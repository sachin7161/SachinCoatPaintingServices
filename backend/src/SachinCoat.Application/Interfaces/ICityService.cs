using SachinCoat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Application.Interfaces
{
    public interface ICityService
    {
        Task<List<CityResponseDto>> GetAllAsync();

        Task<CityResponseDto?> GetByIdAsync(int cityId);

        Task<CityResponseDto> CreateAsync(CreateCityDto request);

        Task<CityResponseDto?> UpdateAsync(int cityId,UpdateCityDto request);

        Task<bool> DeleteAsync(int cityId);
    }
}
