using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Application.DTOs
{
    public class AreaCreateDto
    {
        public string AreaName { get; set; } = string.Empty;

        public int CityId { get; set; }
    }
}
