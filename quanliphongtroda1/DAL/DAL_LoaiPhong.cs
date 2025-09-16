using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using DTO;

namespace DAL
{
    public class DAL_LoaiPhong:SqlConnectionData
    {
        // lấy danh sách loại phòng
        public DataTable getLoaiPhong()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM LoaiPhong",conn);
            DataTable dtLoaiPhong = new DataTable();
            da.Fill(dtLoaiPhong);
            return dtLoaiPhong;
        }

        // thêm loại phòng
        public bool themLoaiPhong (DTO_LoaiPhong lp)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("INSERT INTO LOAIPHONG (TENLOAIPHONG, DONGIA) VALUES(N'{0}','{1}')", lp.TenLoaiPhong, lp.DonGia);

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

        public bool suaLoaiPhong(DTO_LoaiPhong lp)
        {
            try
            {
                
                conn.Open();
                string SQL = string.Format("UPDATE LOAIPHONG SET TENLOAIPHONG = N'{0}',DONGIA = '{1}' WHERE IDLOAIPHONG = '{2}'",lp.TenLoaiPhong,lp.DonGia,lp.IDLoaiPhong);

                // Command (mặc định command type = text )
                SqlCommand cmd = new SqlCommand(SQL, conn);

                // Query và kiểm tra
                if (cmd.ExecuteNonQuery() > 0)
                    return true;

            }
            catch (Exception e) 
            {

            }
            finally
            {
                conn.Close();
            }
            return false;
        }

        public bool xoaLoaiPhong(int id)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("DELETE FROM LOAIPHONG WHERE IDLOAIPHONG = '{0}'",id);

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
        public DataTable timkiemLoaiPhongID(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM LoaiPhong where idloaiphong = @id ", conn);
            da.SelectCommand.Parameters.AddWithValue("@ID", id);
            DataTable dtLoaiPhong = new DataTable();
            da.Fill(dtLoaiPhong);
            return dtLoaiPhong;
        }

        public DataTable timkiemLoaiPhongTen(string ten)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM LoaiPhong where tenloaiphong = @ten", conn);
            da.SelectCommand.Parameters.AddWithValue("@ten", ten);
            DataTable dtLoaiPhong = new DataTable();
            da.Fill(dtLoaiPhong);
            return dtLoaiPhong;
        }
    }


}
