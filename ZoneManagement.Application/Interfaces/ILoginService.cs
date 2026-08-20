using System.Collections.Generic;
using System.Threading.Tasks;
using ZoneManagement.Application.DTOs;

namespace ZoneManagement.Application.Interfaces
{
    public interface ILoginService
    {
        Task<LoginResponseDTO> GetLogins(LoginRequestDTO loginRequest);
    }
}
