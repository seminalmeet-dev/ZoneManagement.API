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
    public class LoginRepository : ILoginRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public LoginRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<LoginResponseDTO> GetLogins(LoginRequestDTO loginRequest)
        {
            try
            {
                LoginResponseDTO response = null;
                using SqlConnection con = _connectionFactory.CreateConnection();
                await con.OpenAsync();
                using SqlCommand cmd = new SqlCommand(SpNames.Login, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@User", loginRequest.UserLoginId);
                cmd.Parameters.AddWithValue("@StatementType", "ValidateUser");
                SqlParameter result = cmd.Parameters.Add("@Result", SqlDbType.Int);
                result.Direction = ParameterDirection.Output;
                using SqlDataReader reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    response = new LoginResponseDTO
                    {
                        UserId = Convert.ToInt32(reader["Login_Id"]),
                        LoginAuthMode = Convert.ToBoolean(reader["LoginAuthMode"]),
                        LoginTimeFrom = reader["FromTime"].ToString() ?? "",
                        DepartmentId = Convert.ToInt32(reader["DepartmentId"]),
                        DesignationId = Convert.ToInt32(reader["DesignationId"]),
                        SuperUser = Convert.ToBoolean(reader["superuser"]),
                        Block = Convert.ToBoolean(reader["block"]),
                        DeletedFlag = reader["DeletedFlag"].ToString() ?? "",
                        UserLoginId = reader["login_name"].ToString() ?? "",
                        ContactMobile = reader["ContactMobile"].ToString() ?? "",
                      
                        SecurityKey = reader["SecurityKey"] == DBNull.Value ? "-" : reader["SecurityKey"].ToString(),
                        SecurityType = reader["SecurityType"] == DBNull.Value ? "-" : reader["SecurityType"].ToString()
                    };
                }
                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

       
    }
}