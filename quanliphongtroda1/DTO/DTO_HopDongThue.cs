using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_HopDongThue
    {
        public int idhopdong { get; set; }
        public string tenhopdong { get;set; }
        public int idphong { get; set; }
        public int idkhachhang { get; set; }
        public int datcoc { get; set; }
        public string ghichu { get; set; }

        public DTO_HopDongThue(int idhopdong, string tenhopdong, int idphong, int idkhachhang, int datcoc, string ghichu)
        {
            this.idhopdong = idhopdong;
            this.tenhopdong = tenhopdong;
            this.idphong = idphong;
            this.idkhachhang = idkhachhang;
            this.datcoc = datcoc;
            this.ghichu = ghichu;
        }
    }
}
