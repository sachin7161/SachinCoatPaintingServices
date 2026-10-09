using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Domain.Entities
{
    public class Area
    {
        public int AreaId { get; set; }

        public string AreaName { get; set; } = string.Empty;

        public int CityId { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
