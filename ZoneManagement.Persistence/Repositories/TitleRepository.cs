using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using ZoneManagement.Application.DTOs;
using ZoneManagement.Application.Interfaces;
using ZoneManagement.Persistence.Connection;
using ZoneManagement.Persistence.StoredProcedures;

namespace ZoneManagement.Persistence.Repositories
{
    public class TitleRepository : ITitleRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public TitleRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<TitleResponseDTO> GetTitle()
        {
            try
            {
                using SqlConnection con = _connectionFactory.CreateConnection();
                await con.OpenAsync();

                using SqlCommand cmd = new SqlCommand(SpNames.Title, con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StatementType", "loadtitle");

                SqlParameter resultParam = cmd.Parameters.Add("@Result", SqlDbType.Int);
                resultParam.Direction = ParameterDirection.Output;

                DataTable dt = new DataTable();

                using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dt);

                int result = Convert.ToInt32(resultParam.Value);

                if (result == 205)
                {
                    return null;
                }

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    TitleResponseDTO response = new TitleResponseDTO
                    {
                        TitleEnglish = row["TitleEnglish"].ToString(),
                        TitleKannada = row["TitleKannada"].ToString(),
                        Footer = row["Footer"].ToString(),
                        Parameter = row["Parameter"].ToString(),
                        City = row["City"].ToString(),
                        UniqueKey = row["UniqueKey"].ToString(),
                        Image1 = row["imageupload"] == DBNull.Value ? null : (byte[])row["imageupload"],
                        Image2 = row["Image2"] == DBNull.Value ? null : (byte[])row["Image2"]
                    };

                    return response;
                }

                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}