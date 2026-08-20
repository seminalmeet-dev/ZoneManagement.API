using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneManagement.Application.DTOs;
using ZoneManagement.Application.Interfaces;

namespace ZoneManagement.Application.Services
{
    public class ZoneService : IZoneService
    {
        private readonly IZoneRepository _repository;

        public ZoneService(IZoneRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ZoneResponseDto>> GetZonesAsync(int cityId)
        {
            return await _repository.GetZonesAsync(cityId);
        }

        public async Task<ZoneResponseDto?> GetZoneByIdAsync(int zoneId)
        {
            return await _repository.GetZoneByIdAsync(zoneId);
        }

        public async Task<int> InsertZoneAsync(ZoneInsertDto dto)
        {
            return await _repository.InsertZoneAsync(dto);
        }

        public async Task<int> UpdateZoneAsync(ZoneUpdateDto dto)
        {
            return await _repository.UpdateZoneAsync(dto);
        }

        public async Task<bool> DeleteZoneAsync(int zoneId)
        {
            return await _repository.DeleteZoneAsync(zoneId);
        }

        public async Task<bool> ZoneExistsAsync(int zoneId)
        {
            return await _repository.ZoneExistsAsync(zoneId);
        }
    }
}
