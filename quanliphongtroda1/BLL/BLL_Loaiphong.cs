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
    public class BLL_Loaiphong
    {
        DAL_LoaiPhong dalLoaiphong = new DAL_LoaiPhong();
        public DataTable getLoaiphong()
        {
            return dalLoaiphong.getLoaiPhong();
        }

        public bool themLoaiphong(DTO_LoaiPhong lp)
        {
            return dalLoaiphong.themLoaiPhong(lp);
        }

        public bool suaLoaiphong(DTO_LoaiPhong lp)
        {
            return dalLoaiphong.suaLoaiPhong(lp);
        }

        public bool xoaLoaiphong(int id)
        {
            return dalLoaiphong.xoaLoaiPhong(id);
        }

        public DataTable timkiemLoaiPhongID(int id)
        {
            return dalLoaiphong.timkiemLoaiPhongID(id);
        }

        public DataTable timkiemLoaiPhongTen(string ten)
        {
            return dalLoaiphong.timkiemLoaiPhongTen(ten);
        }
    }
}
