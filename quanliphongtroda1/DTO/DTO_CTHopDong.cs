using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_CTHopDong
    {
        public int idChiTiet { get; set; }
        public int idHopDong { get; set; }
        public DateTime ngayBatDau { get; set; }
        public DateTime ngayKetThuc { get; set; }
        
        public int daThanhToan { get; set; }

        public DTO_CTHopDong(int idChiTiet, int idHopDong,  DateTime ngayBatDau, DateTime ngayKetThuc,  int daThanhToan)
        {
            this.idChiTiet = idChiTiet;
            this.idHopDong = idHopDong;
            this.ngayBatDau = ngayBatDau;
            this.ngayKetThuc = ngayKetThuc;
            this.daThanhToan = daThanhToan;
        }
    }
}
