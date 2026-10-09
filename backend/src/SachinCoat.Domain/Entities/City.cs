using System;
using System.Collections.Generic;
using System.Text;

namespace SachinCoat.Domain.Entities
{
    public class City
    {
        public int CityId { get; set; }

        public string CityName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
