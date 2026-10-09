using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Domain.Entities
{
    public class Pincode
    {
        public int PincodeId { get; set; }

        public string PincodeValue { get; set; } = string.Empty;

        public int AreaId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
