using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using BLL;
using DTO;

namespace GUI
{
    public partial class frmLoaiPhong : Form
    {
        BLL_Loaiphong bllLoaiphong = new BLL_Loaiphong();
        public frmLoaiPhong()
        {
            InitializeComponent();
            dgloaiphong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            
        }

        private void SetDefaultText()
        {
            txtIDtimkiem.Text = "tìm kiếm...";
            txtIDtimkiem.ForeColor = Color.Gray; // Đặt màu chữ thành xám để phân biệt với dữ liệu thực
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenLoaiPhong.Text != "" && txtGiaThue.Text != "")
            {
                
                if (float.TryParse(txtGiaThue.Text, out float gt))
                {
                    //tạo DTO
                    DTO_LoaiPhong lp = new DTO_LoaiPhong(0,txtTenLoaiPhong.Text, gt);
                    //Thêm
                    if (bllLoaiphong.themLoaiphong(lp))
                    {
                        MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgloaiphong.DataSource = bllLoaiphong.getLoaiphong(); // refresh datagridview
                        xoatxt();
                    }
                    else
                    {
                        MessageBox.Show("Thêm ko thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        xoatxt();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập số giá thuê phòng hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Xin hãy nhập đầy đủ","Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }



        }

        private void frmLoaiPhong_Load(object sender, EventArgs e)
        {
            dgloaiphong.DataSource = bllLoaiphong.getLoaiphong();
            SetDefaultText();
            DoiTenCot();        
            
        }

        void DoiTenCot()
        {
            dgloaiphong.Columns["IDLOAIPHONG"].HeaderText = "ID LOẠI PHÒNG";
            dgloaiphong.Columns["TENLOAIPHONG"].HeaderText = "TÊN LOẠI PHÒNG";
            dgloaiphong.Columns["DONGIA"].HeaderText = "ĐƠN GIÁ";
        }

        void xoatxt()
        {
            txtIDLoaiPhong.Text = "";
            txtTenLoaiPhong.Text = "";
            txtGiaThue.Text = "";
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu có chọn table rồi
            if (dgloaiphong.SelectedRows.Count > 0)
            {
                if (txtIDLoaiPhong.Text != "" && txtTenLoaiPhong.Text != "" && txtGiaThue.Text != "")
                {
                    if(float.TryParse(txtGiaThue.Text, out float gt))
                    {
                        // Lấy row hiện tại
                        DataGridViewRow row = dgloaiphong.SelectedRows[0];
                        int IDlp = Convert.ToInt16(row.Cells[0].Value.ToString());

                        // Tạo DTo
                        DTO_LoaiPhong lp = new DTO_LoaiPhong(IDlp, txtTenLoaiPhong.Text, gt); // Vì ID tự tăng nên để ID số gì cũng dc

                        // Sửa
                        if (bllLoaiphong.suaLoaiphong(lp))
                        {
                            MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgloaiphong.DataSource = bllLoaiphong.getLoaiphong(); // refresh datagridview
                            xoatxt();
                        }
                        else
                        {
                            MessageBox.Show("Sửa ko thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            xoatxt();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng nhập số giá thuê phòng hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    
                }
                else
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Hãy chọn loại phòng muốn sửa","Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu có chọn table rồi
            if (dgloaiphong.SelectedRows.Count > 0)
            {

                // Lấy row hiện tại
                DataGridViewRow row = dgloaiphong.SelectedRows[0];
                int IDlp = Convert.ToInt16(row.Cells[0].Value.ToString());

                // Xóa
                if (bllLoaiphong.xoaLoaiphong(IDlp))
                {
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgloaiphong.DataSource = bllLoaiphong.getLoaiphong(); // refresh datagridview
                    xoatxt();
                }
                else
                {
                    MessageBox.Show("Xóa ko thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    xoatxt();
                }

            }
            else
            {
                MessageBox.Show("Hãy chọn loại phòng muốn xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (txtIDtimkiem.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                try
                {
                    int id = Convert.ToInt32(txtIDtimkiem.Text);
                    dgloaiphong.DataSource = bllLoaiphong.timkiemLoaiPhongID(id);
                }
                catch
                {
                    string ten = txtIDtimkiem.Text;
                    dgloaiphong.DataSource = bllLoaiphong.timkiemLoaiPhongTen(ten);
                }
            }
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (txtIDLoaiPhong.Text == "" || txtTenLoaiPhong.Text == "" || txtGiaThue.Text == "")
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
            }
            else
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
        }

        private void dgloaiphong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Lấy row hiện tại
            DataGridViewRow row = dgloaiphong.SelectedRows[0];

            // Chuyển giá trị lên form
            txtIDLoaiPhong.Text = row.Cells[0].Value.ToString();
            txtTenLoaiPhong.Text = row.Cells[1].Value.ToString();
            txtGiaThue.Text = row.Cells[2].Value.ToString();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgloaiphong.DataSource = bllLoaiphong.getLoaiphong();
            xoatxt();
        }

        private void txtIDtimkiem_Enter(object sender, EventArgs e)
        {
            if (txtIDtimkiem.Text == "tìm kiếm...")
            {
                txtIDtimkiem.Text = "";
                txtIDtimkiem.ForeColor = Color.Black; // Đặt lại màu chữ thành đen khi nhập dữ liệu
            }
        }

        private void txtIDtimkiem_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIDtimkiem.Text))
            {
                SetDefaultText();
            }
        }
    }
}
