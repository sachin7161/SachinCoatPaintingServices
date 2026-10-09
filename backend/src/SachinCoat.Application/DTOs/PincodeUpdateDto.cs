using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Application.DTOs
{
    public class PincodeUpdateDto
    {
        public string PincodeValue { get; set; } = string.Empty;

        public int AreaId { get; set; }
    }
}
