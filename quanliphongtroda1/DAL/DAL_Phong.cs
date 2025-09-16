using DTO;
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
    public class DAL_Phong : SqlConnectionData
    {
        public DataTable getPhong()
        {
            SqlDataAdapter da = new SqlDataAdapter("select P.IDPHONG,P.TENPHONG,P.IDLOAIPHONG,LP.TENLOAIPHONG,LP.DONGIA,\r\ncase\r\n\twhen P.TRANGTHAI = 1 then N'Đã thuê'\r\n\telse N'Chưa thuê'\r\nend as TRANGTHAI,P.MOTA\r\nfrom PHONG P inner join LOAIPHONG LP on P.IDLOAIPHONG = LP.IDLOAIPHONG ", conn);
            DataTable dtPhong = new DataTable();
            da.Fill(dtPhong);
            return dtPhong;
        }

        public DataTable TimkiemphongID(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("select P.IDPHONG,P.TENPHONG,P.IDLOAIPHONG,LP.TENLOAIPHONG,LP.DONGIA,\r\ncase\r\n\twhen P.TRANGTHAI = 1 then N'Đã thuê'\r\n\telse N'Chưa thuê'\r\nend as TRANGTHAI,P.MOTA\r\nfrom PHONG P inner join LOAIPHONG LP on P.IDLOAIPHONG = LP.IDLOAIPHONG where p.idphong = @ID", conn);
            DataTable dtPhongTK = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@ID", id);
            da.Fill(dtPhongTK);
            return dtPhongTK;
        }

        public DataTable TimkiemphongTen(string ten)
        {
            SqlDataAdapter da = new SqlDataAdapter("select P.IDPHONG,P.TENPHONG,P.IDLOAIPHONG,LP.TENLOAIPHONG,LP.DONGIA,\r\ncase\r\n\twhen P.TRANGTHAI = 1 then N'Đã thuê'\r\n\telse N'Chưa thuê'\r\nend as TRANGTHAI,P.MOTA\r\nfrom PHONG P inner join LOAIPHONG LP on P.IDLOAIPHONG = LP.IDLOAIPHONG where p.tenphong = @ten", conn);
            DataTable dtPhongTK = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@ten", ten);
            da.Fill(dtPhongTK);
            return dtPhongTK;
        }


        public bool suaTT_dathue(int id)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("update phong set trangthai = 1 where idphong = '{0}'", id);
                SqlCommand cmd = new SqlCommand(SQL, conn);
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

        public bool suaTT_chuathue(int id)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("update phong set trangthai = 0 from phong inner join HopDong on phong.IDPHONG = HopDong.IDPHONG where HOPDONG.IDHOPDONG = '{0}'", id);
                SqlCommand cmd = new SqlCommand(SQL, conn);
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

        public bool themPhong(DTO_Phong p)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("INSERT INTO PHONG (TENPHONG, IDLOAIPHONG, TRANGTHAI, MOTA) VALUES(N'{0}','{1}','{2}',N'{3}')", p.TenPhong, p.IDLoaiPhong,p.Trangthai,p.Mota);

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

        public bool suaPhong(DTO_Phong p)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("UPDATE PHONG SET TENPHONG  = N'{0}', IDLOAIPHONG = '{1}', MOTA = N'{2}' WHERE IDPHONG = '{3}'" , p.TenPhong, p.IDLoaiPhong,  p.Mota, p.IDPhong);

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


        
        public bool xoaPhong(int id)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("DELETE FROM PHONG WHERE IDPHONG = '{0}'", id);

                // Command (mặc định command type = text )
                SqlCommand cmd = new SqlCommand(SQL, conn);

                // Query và kiểm tra
                if (cmd.ExecuteNonQuery() > 0)
                    return true;
            }
            catch(Exception ex)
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
