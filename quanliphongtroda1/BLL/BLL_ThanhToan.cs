using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;
namespace BLL
{
    public class BLL_ThanhToan
    {
        DAL_ThanhToan dalThanhToan = new DAL_ThanhToan();
        public DataTable getCTcantim(int ID)
        {
            return dalThanhToan.getCTcantim(ID);
        }

        public bool suaTT_dathanhtoan(int ID)
        {
            return dalThanhToan.suaTT_dathanhtoan(ID);
        }
        public bool themLichsutt(DTO_ThanhToan tt)
        {
            return dalThanhToan.themLichSutt(tt);
        }
    }
}
