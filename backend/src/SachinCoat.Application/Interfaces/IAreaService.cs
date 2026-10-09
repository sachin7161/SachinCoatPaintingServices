using SachinCoat.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Application.Interfaces
{
    public interface IAreaService
    {
        Task<IEnumerable<AreaResponseDto>> GetAllAsync();

        Task<AreaResponseDto?> GetByIdAsync(int id);

        Task<AreaResponseDto> CreateAsync(AreaCreateDto dto);

        Task<bool> UpdateAsync(int id, AreaUpdateDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
