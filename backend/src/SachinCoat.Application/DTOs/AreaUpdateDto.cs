using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Application.DTOs
{
    public class AreaUpdateDto
    {
        public string AreaName { get; set; } = string.Empty;

        public int CityId { get; set; }
    }
}
