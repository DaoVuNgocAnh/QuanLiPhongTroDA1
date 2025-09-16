using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_DichVu
    {
        public int IdDichVu { get; set; }
        public string TenDichVu { get;set; }
        public int idChiTiet { get; set; }
        public float Gia1DonVi { get; set; }
        public int CS_Cu { get; set; }
        public int CS_Moi { get; set; }
        public float TongTien { get; set; }
        public string DonVi { get; set; }

        public DTO_DichVu(int iddichvu, string Tendichvu, int idchitiet, float Gia1DonVi, int CS_cu, int CS_moi, float TongTien, string donvi)
        {
            IdDichVu = iddichvu;
            TenDichVu = Tendichvu;
            idChiTiet = idchitiet;
            this.Gia1DonVi = Gia1DonVi;
            this.CS_Cu = CS_cu;
            this.CS_Moi = CS_moi;
            this.TongTien = TongTien;
            this.DonVi = donvi;
        }
    }
}
