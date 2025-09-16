using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;
using System.Data;

namespace BLL
{
    public class BLL_DichVu
    {
        DAL_DichVu dalDichvu = new DAL_DichVu();
        public DataTable getDichVu()
        {
            return dalDichvu.getDichVu();
        }

        public DataTable getDichVuct(int id)
        {
            return dalDichvu.getDichVuct(id);
        }

        public DataTable timkiemDichVuID(int id)
        {
            return dalDichvu.timkiemDichVuID(id);
        }
        public DataTable timkiemDichVuTen(string ten)
        {
            return dalDichvu.timkiemDichVuTen(ten);
        }

        public bool themDichVu(DTO_DichVu dv)
        {
            return dalDichvu.themDichVu(dv);
        }

        public bool suaDichVu(DTO_DichVu dv)
        {
            return dalDichvu.suaDichVu(dv);
        }

        public bool xoaDichVu(int id)
        {
            return dalDichvu.xoaDichVu(id);
        }

        public bool xoaDichVuTheoCT(int id)
        {
            return dalDichvu.xoaDichVuTheoCT(id);
        }
    }
}
