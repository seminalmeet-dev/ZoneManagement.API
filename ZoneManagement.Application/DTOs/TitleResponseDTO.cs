using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZoneManagement.Application.DTOs
{
    public class TitleResponseDTO
    {
        public string SMSSender { set; get; }//Basavaraj 06/09/2013
        public string TitleEnglish { get; set; }
        public string TitleKannada { get; set; }
        public string Parameter { get; set; }
        public string Version { get; set; }
        public byte[] Image1 { get; set; }
        public byte[] Image2 { get; set; }
        public byte[] Image3 { get; set; }
        public string Image { get; set; }
        public string Image2new { get; set; }
        public string Image3new { get; set; }
        public string Footer { get; set; }
        public string City { get; set; }
        public string UniqueKey { get; set; }
        public string loginmode { get; set; }
        public Int32 Moduser { get; set; }
        public Int32 Font { set; get; }//Basavaraj 
        public string Locations { get; set; }
        public string Slabs { get; set; }//Sameera 13/7
        public string PayURL { get; set; }//Sameera 13/7
        private string _imageupload;
        public string imageupload
        {
            get
            {
                return _imageupload;
            }
            set
            {
                _imageupload = value;
            }
        }
        public string UserLoginMode { get; set; }
    }
}
