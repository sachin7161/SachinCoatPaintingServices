using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Application.DTOs
{
    public class PincodeResponseDto
    {
        public int PincodeId { get; set; }

        public string PincodeValue { get; set; } = string.Empty;

        public int AreaId { get; set; }

        public string AreaName { get; set; } = string.Empty;

        public int CityId { get; set; }

        public string CityName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
