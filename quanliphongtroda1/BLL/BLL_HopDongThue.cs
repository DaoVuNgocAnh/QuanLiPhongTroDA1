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
    public class BLL_HopDongThue
    {
        DAL_HopDongThue dalhopdongthue = new DAL_HopDongThue();
        public DataTable getHopDongThue()
        {
            return dalhopdongthue.getHopDongThue();
        }

        public bool themHopDongThue(DTO_HopDongThue hdt)
        {
            return dalhopdongthue.themHdThue(hdt);
        }

        public bool suaHopDongThue(DTO_HopDongThue hdt)
        {
            return dalhopdongthue.suaHdThue(hdt);
        }
        public bool xoaHopDong(int id)
        {
            return dalhopdongthue.xoaHdThue(id);
        }

        
    }
}
