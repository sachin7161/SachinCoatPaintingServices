using System;
using System.Collections.Generic;
using System.Text;
using SachinCoat.Application.DTOs;

namespace SachinCoat.Application.Interfaces
{
    public interface ILocationService
    {
        Task<IEnumerable<LocationResponseDto>> GetAllAsync();

        Task<LocationResponseDto?> GetByIdAsync(int id);

        Task<LocationResponseDto> CreateAsync(LocationCreateDto dto);

        Task<bool> UpdateAsync(int id, LocationUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
