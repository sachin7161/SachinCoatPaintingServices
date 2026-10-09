using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SachinCoat.Application.DTOs
{
    public class UpdateCityDto
    {

        [Required]
        public int CityId { get; set; }
        [Required]
        [StringLength(100)]
        public string CityName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
