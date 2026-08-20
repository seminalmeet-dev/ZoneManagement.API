using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneManagement.Application.DTOs
{
    public class LoginRequestDTO
    {
        public Int32 UserId { get; set; }
        public string UserLoginId { get; set; } = string.Empty;
    }
}
