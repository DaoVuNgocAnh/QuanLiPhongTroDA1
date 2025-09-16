using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;
using System.Data;

namespace BLL
{
    public class BLL_Phong
    {
        DAL_Phong dalphong = new DAL_Phong();
        public DataTable getphong()
        {
            return dalphong.getPhong();
        }


        public bool suaTT_dathue(int id)
        {
            return dalphong.suaTT_dathue(id);
        }

        public bool suaTT_chuathue(int id)
        {
            return dalphong.suaTT_chuathue(id);
        }

        public bool themPhong(DTO_Phong p)
        {
            return dalphong.themPhong(p);
        }

        public bool suaPhong(DTO_Phong p)
        {
            return dalphong.suaPhong(p);
        }


        public event EventHandler<string> ErrorOccurred;
        public bool xoaPhong(int id)
        {            
            return dalphong.xoaPhong(id);
        }

        public DataTable timkiemPhongID(int id)
        {
            return dalphong.TimkiemphongID(id);
        }

        public DataTable timkiemPhongTen(string ten)
        {
            return dalphong.TimkiemphongTen(ten);
        }
    }
}
