using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{

    public class DAL_KhachHang:SqlConnectionData
    {
        public DataTable getKhachHang()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT IDKHACHHANG, TENKHACHHANG, NGAYSINH, case\r\n\twhen GIOITINH = 1 then N'NAM'\r\n\telse N'NỮ'\r\nend as GIOITINH, QUEQUAN, SDT FROM KHACHHANG", conn);
            DataTable dtkhachhang = new DataTable();
            da.Fill(dtkhachhang);
            return dtkhachhang;
        }

        public DataTable timkiemKhachhangID(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT IDKHACHHANG, TENKHACHHANG, NGAYSINH, case\r\n\twhen GIOITINH = 1 then N'NAM'\r\n\telse N'NỮ'\r\nend as GIOITINH, QUEQUAN, SDT FROM KHACHHANG where idkhachhang = @idkhachhang", conn);
            da.SelectCommand.Parameters.AddWithValue("@idkhachhang", id);
            DataTable dtkhachhangtk = new DataTable();
            da.Fill(dtkhachhangtk);
            return dtkhachhangtk;
        }

        public DataTable timkiemKhachhangTen(string ten)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT IDKHACHHANG, TENKHACHHANG, NGAYSINH, case\r\n\twhen GIOITINH = 1 then N'NAM'\r\n\telse N'NỮ'\r\nend as GIOITINH, QUEQUAN, SDT FROM KHACHHANG where tenkhachhang = @tenkhachhang", conn);
            da.SelectCommand.Parameters.AddWithValue("@tenkhachhang", ten);
            DataTable dtkhachhangtk = new DataTable();
            da.Fill(dtkhachhangtk);
            return dtkhachhangtk;
        }

        public bool themKhachHang(DTO_KhachHang kh)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("INSERT INTO KHACHHANG (TENKHACHHANG, NGAYSINH, GIOITINH, QUEQUAN, SDT) VALUES(N'{0}','{1}','{2}',N'{3}','{4}')", kh.TenKhach, kh.NgaySinh, kh.GioiTinh, kh.QueQuan,kh.SDT);

                // Command (mặc định command type = text )
                SqlCommand cmd = new SqlCommand(SQL, conn);

                // Query và kiểm tra
                if (cmd.ExecuteNonQuery() > 0)
                    return true;
            }
            catch
            {

            }
            finally
            {
                conn.Close();
            }
            return false;
        }

        public bool suaKhachHang(DTO_KhachHang kh)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("UPDATE KHACHHANG SET TENKHACHHANG  = N'{0}', NGAYSINH = '{1}', GIOITINH = '{2}', QUEQUAN = N'{3}', SDT = '{4}' WHERE IDKHACHHANG = '{5}'", kh.TenKhach, kh.NgaySinh, kh.GioiTinh, kh.QueQuan, kh.SDT, kh.IdKhach);

                // Command (mặc định command type = text )
                SqlCommand cmd = new SqlCommand(SQL, conn);

                // Query và kiểm tra
                if (cmd.ExecuteNonQuery() > 0)
                    return true;

            }
            catch 
            {

            }
            finally
            {
                conn.Close();
            }
            return false;
        }

        public bool xoaKhachHang(int id)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("DELETE FROM KHACHHANG WHERE IDKHACHHANG = '{0}'", id);

                // Command (mặc định command type = text )
                SqlCommand cmd = new SqlCommand(SQL, conn);

                // Query và kiểm tra
                if (cmd.ExecuteNonQuery() > 0)
                    return true;
            }
            catch (Exception ex)
            {

            }
            finally
            {
                conn.Close();
            }
            return false;
        }
    }
}
