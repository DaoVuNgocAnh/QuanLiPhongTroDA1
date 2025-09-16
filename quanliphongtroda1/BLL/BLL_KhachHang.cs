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
    public class BLL_KhachHang
    {
        DAL_KhachHang dalkhachhang = new DAL_KhachHang();
        public DataTable getKhachHang()
        {
            return dalkhachhang.getKhachHang();
        }

        public DataTable timkiemKhachhangID(int id)
        {
            return dalkhachhang.timkiemKhachhangID(id);
        }
        public DataTable timkiemKhachhangTen(string ten)
        {
            return dalkhachhang.timkiemKhachhangTen(ten);
        }
        public bool themKhachHang(DTO_KhachHang kh)
        {
            return dalkhachhang.themKhachHang(kh);
        }

        public bool suaKhachHang(DTO_KhachHang kh)
        {
            return dalkhachhang.suaKhachHang(kh);
        }

        public bool xoaKhachHang(int id)
        {
            return dalkhachhang.xoaKhachHang(id);
        }
    }
}
