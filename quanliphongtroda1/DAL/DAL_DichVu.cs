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
    public class DAL_DichVu:SqlConnectionData
    {
        public DataTable getDichVu()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM DICHVU", conn);
            DataTable dtDichVu = new DataTable();
            da.Fill(dtDichVu);
            return dtDichVu;
        }

        public DataTable getDichVuct(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("select dv.IDDICHVU, dv.TenDICHVU, dv.GIA1DonVi, sum(dv.CS_Moi - dv.CS_Cu) as CHISO, dv.TongTien, dv.DONVI from Dichvu dv inner join CTHopDong ct on dv.IDCHITIET = ct.IDCHITIET\r\n\t\t\t\t\t\twhere dv.IDCHITIET = @idchitiet\r\n\t\t\t\t\t\tGROUP BY dv.IDDICHVU, dv.TenDICHVU, dv.GIA1DonVi,dv.TongTien, dv.DONVI;", conn);
            DataTable dtDichVuct = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@idchitiet", id);
            da.Fill(dtDichVuct);
            return dtDichVuct;
        }

        public DataTable timkiemDichVuID(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM DICHVU where iddichvu = @iddichvu", conn);
            DataTable dtDichVutk = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@iddichvu", id);
            da.Fill(dtDichVutk);
            return dtDichVutk;
        }

        public DataTable timkiemDichVuTen(string ten)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM DICHVU where tendichvu = @tendichvu", conn);
            DataTable dtDichVutk = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@tendichvu", ten);
            da.Fill(dtDichVutk);
            return dtDichVutk;
        }
        public bool themDichVu(DTO_DichVu dv)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("INSERT INTO DICHVU (TENDICHVU, IDCHITIET, GIA1DONVI, CS_CU, CS_MOI, TONGTIEN, DONVI) VALUES(N'{0}','{1}','{2}','{3}','{4}','{5}',N'{6}')", dv.TenDichVu, dv.idChiTiet, dv.Gia1DonVi, dv.CS_Cu, dv.CS_Moi, dv.TongTien, dv.DonVi);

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

        public bool suaDichVu(DTO_DichVu dv)
        {
            try
            {

                conn.Open();
                string SQL = string.Format("UPDATE DICHVU SET TENDICHVU = N'{0}', IDCHITIET = '{1}', GIA1DONVI = '{2}', CS_CU = '{3}', CS_MOI = '{4}', TONGTIEN = '{5}', DONVI = '{6}' WHERE IDDICHVU = '{7}'", dv.TenDichVu, dv.idChiTiet, dv.Gia1DonVi, dv.CS_Cu, dv.CS_Moi, dv.TongTien, dv.DonVi, dv.IdDichVu);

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

        public bool xoaDichVu(int id)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("DELETE FROM DICHVU WHERE IDDICHVU = '{0}'", id);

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

        public bool xoaDichVuTheoCT(int id)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("DELETE FROM DICHVU WHERE IDCHITIET = '{0}'", id);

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
