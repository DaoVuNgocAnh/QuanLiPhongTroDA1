using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_LoaiPhong
    {
        public int IDLoaiPhong { get; set; }
        public string TenLoaiPhong { get; set; }
        public float DonGia { get; set; }
        public DTO_LoaiPhong(int idloaiphong, string tenLoaiPhong, float donGia)
        {
            IDLoaiPhong = idloaiphong;
            TenLoaiPhong = tenLoaiPhong;
            DonGia = donGia;
        }
    }
    
}
