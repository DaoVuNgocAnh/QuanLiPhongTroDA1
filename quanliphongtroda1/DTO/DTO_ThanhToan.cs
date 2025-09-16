using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ThanhToan
    {
        public int Idthanhtoan { get; set; }
        public int Idchitiet { get; set; }
        public string Tenhopdong { get; set; }
        public string Tenphong { get; set; }
        public DateTime Ngaybatdau { get; set; }
        public DateTime Ngayketthuc { get; set; }
        public int Tiendichvu { get; set; }
        public int Tienphong { get; set; }
        public int Tongtien { get; set; }
        public string Ghichu { get; set; }
        public string tenkh { get; set; }
        public string sdt { get; set; }
        public string quequan { get;set; }
        public int dongia { get; set; }
        public DTO_ThanhToan(int idthanhtoan, int idchitiet, string tenhopdong, string tenphong, DateTime ngaybatdau, DateTime ngayketthuc, int tiendichvu, int tienphong, int tongtien, string ghichu, string tenkh, string sdt, string quequan, int dongia)
        {
            Idthanhtoan = idthanhtoan;
            Idchitiet = idchitiet;
            Tenhopdong = tenhopdong;
            Tenphong = tenphong;
            Ngaybatdau = ngaybatdau;
            Ngayketthuc = ngayketthuc;
            Tiendichvu = tiendichvu;
            Tienphong = tienphong;
            Tongtien = tongtien;
            Ghichu = ghichu;
            this.tenkh = tenkh;
            this.sdt = sdt;
            this.quequan = quequan;
            this.dongia = dongia;
        }
    }
}
