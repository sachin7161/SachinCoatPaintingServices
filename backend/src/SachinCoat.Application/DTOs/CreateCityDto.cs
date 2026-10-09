using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SachinCoat.Application.DTOs
{
    public class CreateCityDto
    {
        [Required]
        [StringLength(100)]
        public string CityName { get; set; } = string.Empty;
    }
}
