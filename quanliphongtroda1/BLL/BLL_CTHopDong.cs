using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class BLL_CTHopDong
    {
        DAL_CTHopDong dalchiTietHD = new DAL_CTHopDong();
        public DataTable getChiTietHD(int id)
        {
            return dalchiTietHD.getChiTietHD(id);
        }

        public DataTable getChitietchuaTT()
        {
            return dalchiTietHD.getChiTietchuaTT();
        }
        public DataTable getChiTiet()
        {
            return dalchiTietHD.getChiTiet();
        }

        public DataTable timkiemCTID(int id)
        {
            return dalchiTietHD.timkiemCTID(id);
        }

        public bool themCTHopDong(DTO_CTHopDong cthd)
        {
            return dalchiTietHD.themCTHopDong(cthd);
        }

        public bool xoaCTHopDong(int id)
        {
            return dalchiTietHD.xoaCTHopDong(id);
        }

        public bool xoaCTHDtheoIDhd(int id)
        {
            return dalchiTietHD.xoaCThdtheoidhd(id);
        }
        public bool suaCTHopDong(DTO_CTHopDong cthd)
        {
            return dalchiTietHD.suaCTHopDong(cthd) ;
        }
    }
}
