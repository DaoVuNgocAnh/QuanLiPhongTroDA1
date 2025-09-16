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
    public class DAL_LichSuThanhToan:SqlConnectionData
    {
        public DataTable getLichSu()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM THANHTOAN", conn);
            DataTable dtLichsu = new DataTable();
            da.Fill(dtLichsu);
            return dtLichsu;
        }

        public DataTable timkiemLichSu(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM THANHTOAN where idTHANHTOAN = @id", conn);
            da.SelectCommand.Parameters.AddWithValue("@ID", id);
            DataTable dtLichSu = new DataTable();
            da.Fill(dtLichSu);
            return dtLichSu;
        }

        public DataTable getLichSuDatetime(DateTime ngaybd, DateTime ngaykt)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM THANHTOAN where ngaybatdau >= @ngaybd and ngayketthuc <= @ngaykt", conn);
            da.SelectCommand.Parameters.AddWithValue("@ngaybd", ngaybd);
            da.SelectCommand.Parameters.AddWithValue("@ngaykt", ngaykt);
            DataTable dtLichsu = new DataTable();
            da.Fill(dtLichsu);
            return dtLichsu;
        }

    }
}
