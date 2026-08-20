using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZoneManagement.Application.Interfaces;
using ZoneManagement.Application.DTOs;

namespace ZoneManagement.Application.Services
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _repository;

        public LoginService(ILoginRepository repository)
        {
            _repository = repository;
        }

        public async Task<LoginResponseDTO> GetLogins(LoginRequestDTO loginRequest)
        {
            return await _repository.GetLogins(loginRequest);
        }
    }
}
