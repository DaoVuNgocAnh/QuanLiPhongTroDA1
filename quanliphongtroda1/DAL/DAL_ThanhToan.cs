using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_ThanhToan:SqlConnectionData
    {
        public DataTable getCTcantim(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("select ct.idchitiet, hd.TENHOPDONG, p.TenPhong, ct.NGAYBATDAU, ct.NGAYKETTHUC,DATEDIFF(MONTH, ct.NGAYBATDAU, ct.NGAYKETTHUC) AS MonthsDifference, SUM(DATEDIFF(MONTH, ct.NGAYBATDAU, ct.NGAYKETTHUC) * lp.DonGia) as giaphong, kh.TenKhachHang, kh.SDT, kh.QueQuan, lp.DonGia from CTHopDong ct inner join HopDong hd on ct.IDHOPDONG = hd.IDHOPDONG\r\n\t\t\t\t\t\tinner join Phong p on hd.IDPHONG = p.IDPHONG\r\n\t\t\t\t\t\tinner join LoaiPhong lp on p.IDLoaiPhong = lp.IDLoaiPhong\r\n\t\t\t\t\t\t inner join khachhang kh on hd.IDKhachHang = kh.IDKhachHang where IDCHITIET = @idchitiet\r\n\t\t\t\t\t\tGROUP BY ct.IDCHITIET, hd.TENHOPDONG, p.TenPhong, ct.NGAYBATDAU, ct.NGAYKETTHUC, kh.TenKhachHang, kh.SDT, kh.QueQuan, lp.DonGia", conn);
            DataTable dtChitiet = new DataTable();
            da.SelectCommand.Parameters.AddWithValue("@idchitiet", id);
            da.Fill(dtChitiet);
            return dtChitiet;

        }

        public bool suaTT_dathanhtoan(int id)
        {
            try
            {
                conn.Open();
                string SQL = string.Format("update cthopdong set dathanhtoan = 1 where idchitiet = '{0}'", id);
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

        public bool themLichSutt(DTO_ThanhToan tt)
        {
            try
            {
                //để ID là identity (giá trị tự tăng dần) nên ko cần fải insert ID
                conn.Open();
                string SQL = string.Format("INSERT INTO THANHTOAN (IDCHITIET, TENHOPDONG, TENPHONG, NGAYBATDAU, NGAYKETTHUC, TIENDICHVU, TIENPHONG, TONGTIEN, GHICHU, tenkhachhang, sdt, quequan, dongia) VALUES('{0}',N'{1}',N'{2}','{3}','{4}','{5}','{6}','{7}',N'{8}',N'{9}','{10}',N'{11}','{12}')", tt.Idchitiet, tt.Tenhopdong, tt.Tenphong, tt.Ngaybatdau, tt.Ngayketthuc, tt.Tiendichvu, tt.Tienphong, tt.Tongtien, tt.Ghichu, tt.tenkh, tt.sdt, tt.quequan, tt.dongia);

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
