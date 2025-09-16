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
    public class BLL_LichSuThanhToan
    {
        DAL_LichSuThanhToan dallichsu = new DAL_LichSuThanhToan();
        public DataTable getLichSu()
        {
            return dallichsu.getLichSu();
        }

        public DataTable timkiemLichSu(int id)
        {
            return dallichsu.timkiemLichSu(id);
        }

        public DataTable getlichsuDatetime(DateTime ngaybd, DateTime ngaykt)
        {
            return dallichsu.getLichSuDatetime(ngaybd, ngaykt);
        }
    }
}
