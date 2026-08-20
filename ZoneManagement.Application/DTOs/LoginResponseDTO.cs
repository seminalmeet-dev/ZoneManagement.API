using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneManagement.Application.DTOs
{
    public class LoginResponseDTO
    {
        public int UserId { get; set; }
        public string UserLoginId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }
        public int DesignationId { get; set; }

        public int ZoneId { get; set; }

        public bool SuperUser { get; set; }

        public string Token { get; set; } = string.Empty;
        public bool LoginAuthMode { get; set; }
        public string CommentType { get; set; }
        public string DepartmentName { get; set; }
        public int GCDstatus { get; set; }
        public string DesignationName { get; set; }
        public string MAC { get; set; }
        public string OpMobileNo { get; set; }
        public string FingerPrint { get; set; }
        public string Remarks { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public bool Block
        {
            get;
            set;
        }
        private string _contactmobile;
        public string ContactMobile
        {
            get
            {
                return _contactmobile;
            }
            set
            {
                _contactmobile = value;
            }
        }
        public string SecurityKey { get; set; }//abdur rehman 21-2-2025
        public string SecurityType { get; set; }
        public string LoginTimeFrom { get; set; }
        public string LoginTimeTo { get; set; }
        public string Version { get; set; }
        public string UserType { get; set; }
        public Int32 Authentication { get; set; }
        public string UserName { get; set; }
        public string ProfilePassword { get; set; }
        public string DeletedBy { get; set; }
        public string DeletedTime { get; set; }
        public string DeletedFlag { get; set; }
        public string Reasonforreset { get; set; }
        public string ISOFingerPrint { get; set; }//Huzaifa New Biometeric
    }
}
