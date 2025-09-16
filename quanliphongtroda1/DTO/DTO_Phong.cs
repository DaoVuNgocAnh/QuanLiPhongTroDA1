using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_Phong
    {
        public int IDPhong { get; set; }
        public int IDLoaiPhong { get; set; }
        public string TenPhong { get; set; }
        public int Trangthai { get; set; }
        public string Mota { get; set; }

        public DTO_Phong(int iDPhong, string tenphong, int iDLoaiPhong, int trangthai,string mota)
        {
            IDPhong = iDPhong;
            TenPhong = tenphong;
            IDLoaiPhong = iDLoaiPhong;
            Trangthai = trangthai;
            Mota = mota;

        }

        public DTO_Phong(int iDPhong, string tenphong, int iDLoaiPhong, string mota)
        {
            IDPhong = iDPhong;
            TenPhong = tenphong;
            IDLoaiPhong = iDLoaiPhong;
            Mota = mota;
        }
    }
}
