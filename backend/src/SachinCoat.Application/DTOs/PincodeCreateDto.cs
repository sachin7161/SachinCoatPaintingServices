using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Application.DTOs
{
    public class PincodeCreateDto
    {
        public string PincodeValue { get; set; } = string.Empty;

        public int AreaId { get; set; }
    }
}
