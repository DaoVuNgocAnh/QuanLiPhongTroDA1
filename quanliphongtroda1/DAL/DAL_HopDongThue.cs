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
    public class DAL_HopDongThue:SqlConnectionData
    {
        public DataTable getHopDongThue()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT \r\n    hd.IDHOPDONG,\r\n    hd.TENHOPDONG,\r\n    hd.IDPHONG,\r\n    p.TenPhong,\r\n    hd.IDKHACHHANG,\r\n    kh.TenKhachHang,\r\n    hd.DATCOC,\r\n    hd.GHICHU \r\nFROM \r\n    HopDong hd \r\nINNER JOIN \r\n    Phong p ON hd.IDPHONG = p.IDPHONG\r\nINNER JOIN \r\n    KhachHang kh ON hd.IDKhachHang = kh.IDKhachHang;", conn);
            DataTable dtHD = new DataTable();
            da.Fill(dtHD);
            return dtHD;
            
        }

        public bool themHdThue(DTO_HopDongThue hdt)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("INSERT INTO HOPDONG (TENHOPDONG, IDPHONG, IDKHACHHANG, DATCOC, GHICHU) VALUES(N'{0}','{1}','{2}','{3}',N'{4}')", hdt.tenhopdong, hdt.idphong, hdt.idkhachhang, hdt.datcoc, hdt.ghichu);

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

        public bool suaHdThue(DTO_HopDongThue hdt)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("UPDATE HOPDONG SET TENHOPDONG  = N'{0}', IDPHONG = '{1}', IDKHACHHANG = '{2}', DATCOC = '{3}', GHICHU = N'{4}' WHERE IDHOPDONG = '{5}'", hdt.tenhopdong, hdt.idphong, hdt.idkhachhang, hdt.datcoc, hdt.ghichu, hdt.idhopdong);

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

        public bool xoaHdThue(int id)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("DELETE FROM HOPDONG WHERE IDHOPDONG = '{0}'", id);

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
                conn.Close() ;
            }
            return false;
        }

        
    }
}
