using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneManagement.Application.DTOs
{
    public class ZoneResponseDto
    {
        public int ZoneId { get; set; }

        public int CityId { get; set; }

        public string CityName { get; set; } = string.Empty;

        public string ZoneName { get; set; } = string.Empty;

        public string ZoneDesc { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
    }
}
