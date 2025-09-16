using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data;

namespace DAL
{
    public class SqlConnectionData
    {
        //tạo chuỗi kết nối cơ sở dữ liệu
        public SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-4LS11N0\SQLEXPRESS;Initial Catalog=Doan1_DaoVuNgocAnh;Integrated Security=True");//khởi tạo connect
       
    }
    
}
