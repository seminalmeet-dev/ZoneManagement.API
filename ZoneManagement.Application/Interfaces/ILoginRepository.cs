using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneManagement.Application.DTOs;

namespace ZoneManagement.Application.Interfaces
{
    public interface ILoginRepository
    {
        Task<LoginResponseDTO> GetLogins(LoginRequestDTO loginRequest);
    }
}
