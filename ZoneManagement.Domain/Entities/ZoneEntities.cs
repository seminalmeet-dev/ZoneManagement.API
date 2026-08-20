using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneManagement.Domain.Entities
{
    public class ZoneEntities
    {
        public int ZoneId { get; set; }

        public int CityId { get; set; }

        public string ZoneName { get; set; } = string.Empty;

        public string ZoneDesc { get; set; } = string.Empty;

        public string? ImagePath { get; set; }

        public string? CityName { get; set; }

        public int CreatedBy { get; set; }

        public int ModifiedBy { get; set; }
    }
}
