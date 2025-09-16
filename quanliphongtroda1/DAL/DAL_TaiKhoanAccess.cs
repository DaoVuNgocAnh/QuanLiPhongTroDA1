using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class DAL_TaiKhoanAccess:SqlConnectionData
    {
        public DataTable GetTaiKhoan(string taiKhoan, string matKhau)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT tk.*, q.TenQuyen FROM TaiKhoan tk INNER JOIN Quyen q ON tk.FK_Maquyen = q.MaQuyen WHERE TaiKhoan = @TaiKhoan AND MatKhau = @MatKhau", conn);
            da.SelectCommand.Parameters.AddWithValue("@TaiKhoan", taiKhoan);
            da.SelectCommand.Parameters.AddWithValue("@MatKhau", matKhau);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool UpdateMatKhau(string TaiKhoan,string matkhau, string matKhauMoi)
        {
            string query = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE  TaiKhoan = @TaiKhoan AND MatKhau = @MatKhau";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TaiKhoan", TaiKhoan);
            cmd.Parameters.AddWithValue("@MatKhau", matkhau);
            cmd.Parameters.AddWithValue("@MatKhauMoi", matKhauMoi);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }
    }
}
