using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneManagement.Application.DTOs;

namespace ZoneManagement.Application.Interfaces
{
    public interface IZoneRepository
    {
        Task<List<ZoneResponseDto>> GetZonesAsync(int cityId);

        Task<ZoneResponseDto?> GetZoneByIdAsync(int zoneId);

        Task<int> InsertZoneAsync(ZoneInsertDto dto);

        Task<int> UpdateZoneAsync(ZoneUpdateDto dto);

        Task<bool> DeleteZoneAsync(int zoneId);

        Task<bool> ZoneExistsAsync(int zoneId);
    }
}
