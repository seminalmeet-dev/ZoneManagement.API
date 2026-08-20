using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneManagement.Application.DTOs
{
    public class ZoneInsertDto
    {
        public int CityId { get; set; }

        public string ZoneName { get; set; } = string.Empty;

        public string ZoneDesc { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public int CreatedBy { get; set; }
    }
}
