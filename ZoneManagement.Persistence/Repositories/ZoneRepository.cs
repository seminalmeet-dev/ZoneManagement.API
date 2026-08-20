using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneManagement.Application.DTOs;
using ZoneManagement.Application.Interfaces;
using ZoneManagement.Persistence.Connection;
using ZoneManagement.Persistence.StoredProcedures;

namespace ZoneManagement.Persistence.Repositories
{
    public class ZoneRepository : IZoneRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public ZoneRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<ZoneResponseDto>> GetZonesAsync(int cityId)
        {
            try
            {
                List<ZoneResponseDto> zones = new();

                using SqlConnection con = _connectionFactory.CreateConnection();

                await con.OpenAsync();

                using SqlCommand cmd = new SqlCommand(SpNames.ZoneMaster, con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CityId", cityId);
                cmd.Parameters.AddWithValue("@StatementType", "Get");

                SqlParameter result = cmd.Parameters.Add("@Result", SqlDbType.Int);
                result.Direction = ParameterDirection.Output;

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    zones.Add(new ZoneResponseDto
                    {
                        ZoneId = Convert.ToInt32(reader["Zone_id"]),
                        CityId = Convert.ToInt32(reader["City_id"]),
                        CityName = reader["City_Name"].ToString() ?? "",
                        ZoneName = reader["Zone_name"].ToString() ?? "",
                        ZoneDesc = reader["Zone_desc"].ToString() ?? "",
                        ImagePath = reader["Zone_Image"].ToString()
                    });
                }

                return zones;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ZoneResponseDto?> GetZoneByIdAsync(int zoneId)
        {
            try
            {
                using SqlConnection con = _connectionFactory.CreateConnection();

                await con.OpenAsync();

                using SqlCommand cmd = new SqlCommand(SpNames.ZoneMaster, con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ZoneId", zoneId);
                cmd.Parameters.AddWithValue("@StatementType", "Edit");

                SqlParameter result = cmd.Parameters.Add("@Result", SqlDbType.Int);
                result.Direction = ParameterDirection.Output;

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new ZoneResponseDto
                    {
                        ZoneId = Convert.ToInt32(reader["Zone_id"]),
                        CityId = Convert.ToInt32(reader["City_id"]),
                        CityName = reader["City_Name"].ToString() ?? "",
                        ZoneName = reader["Zone_name"].ToString() ?? "",
                        ZoneDesc = reader["Zone_desc"].ToString() ?? "",
                        ImagePath = reader["Zone_Image"].ToString()
                    };
                }

                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> InsertZoneAsync(ZoneInsertDto dto)
        {
            try
            {
                using SqlConnection con = _connectionFactory.CreateConnection();

                await con.OpenAsync();

                using SqlCommand cmd = new SqlCommand(SpNames.ZoneMaster, con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CityId", dto.CityId);
                cmd.Parameters.AddWithValue("@ZoneName", dto.ZoneName);
                cmd.Parameters.AddWithValue("@ZoneDescrpn", dto.ZoneDesc);
                cmd.Parameters.AddWithValue("@ZoneImage", dto.ImagePath ?? "");
                cmd.Parameters.AddWithValue("@Adduser", dto.CreatedBy);
                cmd.Parameters.AddWithValue("@StatementType", "Insert");

                SqlParameter result = cmd.Parameters.Add("@Result", SqlDbType.Int);
                result.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                return Convert.ToInt32(result.Value);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<int> UpdateZoneAsync(ZoneUpdateDto dto)
        {
            try
            {
                using SqlConnection con = _connectionFactory.CreateConnection();

                await con.OpenAsync();

                using SqlCommand cmd = new SqlCommand(SpNames.ZoneMaster, con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ZoneId", dto.ZoneId);
                cmd.Parameters.AddWithValue("@CityId", dto.CityId);
                cmd.Parameters.AddWithValue("@ZoneName", dto.ZoneName);
                cmd.Parameters.AddWithValue("@ZoneDescrpn", dto.ZoneDesc);
                cmd.Parameters.AddWithValue("@ZoneImage", dto.ImagePath ?? "");
                cmd.Parameters.AddWithValue("@Moduser", dto.ModifiedBy);
                cmd.Parameters.AddWithValue("@StatementType", "Update");

                SqlParameter result = cmd.Parameters.Add("@Result", SqlDbType.Int);
                result.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                return Convert.ToInt32(result.Value);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<bool> DeleteZoneAsync(int zoneId)
        {
            try
            {
                using SqlConnection con = _connectionFactory.CreateConnection();

                await con.OpenAsync();

                using SqlCommand cmd = new SqlCommand(SpNames.ZoneMaster, con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ZoneId", zoneId);
                cmd.Parameters.AddWithValue("@StatementType", "Delete");

                SqlParameter result = cmd.Parameters.Add("@Result", SqlDbType.Int);
                result.Direction = ParameterDirection.Output;

                await cmd.ExecuteNonQueryAsync();

                return Convert.ToInt32(result.Value) != 205;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> ZoneExistsAsync(int zoneId)
        {
            try
            {
                using SqlConnection con = _connectionFactory.CreateConnection();

                await con.OpenAsync();

                using SqlCommand cmd = new SqlCommand(SpNames.ZoneMaster, con);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ZoneId", zoneId);
                cmd.Parameters.AddWithValue("@StatementType", "Edit");

                SqlParameter result = cmd.Parameters.Add("@Result", SqlDbType.Int);
                result.Direction = ParameterDirection.Output;

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();

                return await reader.ReadAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
