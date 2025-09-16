using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_KhachHang
    {
        public int IdKhach { get; set; }
        public string TenKhach { get; set; }
        public DateTime NgaySinh { get; set; }
        public int GioiTinh { get; set; }
        public string QueQuan { get; set; }
        public string SDT { get;set; }
        public DTO_KhachHang(int idKhach, string tenKhach, DateTime ngaySinh, int gioiTinh, string queQuan, string sDT)
        {
            IdKhach = idKhach;
            TenKhach = tenKhach;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            QueQuan = queQuan;
            SDT = sDT;
        }
    }
}
