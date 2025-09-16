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
    public class DAL_CTHopDong:SqlConnectionData
    {
        public DataTable getChiTietHD(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("select cthd.IDCHITIET, cthd.IDHOPDONG, cthd.NGAYBATDAU, cthd.NGAYKETTHUC, case when cthd.DATHANHTOAN = 1 then N'Đã thanh toán' else N'Chưa thanh toán' end as DATHANHTOAN from CTHopDong cthd inner join HopDong hd on cthd.IDHOPDONG = hd.IDHOPDONG where cthd.IDHOPDONG = @ID", conn);
            DataTable dtChitiet = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@ID", id);
            da.Fill(dtChitiet);
            return dtChitiet;
            
        }

        public DataTable getChiTietchuaTT()
        {
            SqlDataAdapter da = new SqlDataAdapter("select IDCHITIET, IDHOPDONG, NGAYBATDAU, NGAYKETTHUC, case when DATHANHTOAN = 1 then N'Đã thanh toán' else N'Chưa thanh toán' end as DATHANHTOAN from CTHopDong where DATHANHTOAN = 0", conn);
            DataTable dtChitiet = new DataTable();
            da.Fill(dtChitiet);
            return dtChitiet;

        }

        public DataTable getChiTiet()
        {
            SqlDataAdapter da = new SqlDataAdapter("select  IDCHITIET, IDHOPDONG, NGAYBATDAU, NGAYKETTHUC, case when DATHANHTOAN = 1 then N'Đã thanh toán' else N'Chưa thanh toán' end as DATHANHTOAN from CTHopDong", conn);
            DataTable dtChitiet2 = new DataTable();
            da.Fill(dtChitiet2);
            return dtChitiet2;

        }

        public DataTable timkiemCTID(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("select  IDCHITIET, IDHOPDONG, NGAYBATDAU, NGAYKETTHUC, case when DATHANHTOAN = 1 then N'Đã thanh toán' else N'Chưa thanh toán' end as DATHANHTOAN from CTHopDong where IDCHITIET = @ID ", conn);
            DataTable dtChitiettk = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@ID", id);
            da.Fill(dtChitiettk);
            return dtChitiettk;

        }


        public bool themCTHopDong(DTO_CTHopDong cthd)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("INSERT INTO CTHOPDONG (IDHOPDONG, NGAYBATDAU, NGAYKETTHUC, DATHANHTOAN) VALUES('{0}','{1}','{2}','{3}')", cthd.idHopDong, cthd.ngayBatDau, cthd.ngayKetThuc, cthd.daThanhToan);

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

        public bool xoaCTHopDong(int id)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("DELETE FROM CTHopDong WHERE IDCHITIET = '{0}'", id);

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

        public bool xoaCThdtheoidhd(int id)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("DELETE FROM CTHopDong WHERE IDhopdong = '{0}'", id);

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

        public bool suaCTHopDong(DTO_CTHopDong cthd)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("UPDATE CTHOPDONG SET IDHOPDONG = N'{0}', NGAYBATDAU = '{1}', NGAYKETTHUC = '{2}', DATHANHTOAN = '{3}' WHERE IDCHITIET = '{4}'", cthd.idHopDong, cthd.ngayBatDau, cthd.ngayKetThuc, cthd.daThanhToan, cthd.idChiTiet);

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
    }
}
