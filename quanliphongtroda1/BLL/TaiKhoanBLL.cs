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
    public class TaiKhoanBLL
    {
        private DAL_TaiKhoanAccess taiKhoanDAL = new DAL_TaiKhoanAccess();

        public DataTable DangNhap(string taiKhoan, string matKhau)
        {
            return taiKhoanDAL.GetTaiKhoan(taiKhoan, matKhau);
        }

        public bool DoiMatKhau(string TaiKhoan, string matkhau, string matKhauMoi)
        {
            return taiKhoanDAL.UpdateMatKhau(TaiKhoan, matkhau, matKhauMoi);
        }
    }
}
