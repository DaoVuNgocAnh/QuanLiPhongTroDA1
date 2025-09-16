using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BLL;
using System.Net.NetworkInformation;

namespace GUI
{
    public partial class frmPhong : Form
    {
        BLL_Phong bllphong = new BLL_Phong();
        BLL_Loaiphong bllloaiphong = new BLL_Loaiphong();
        
        public frmPhong()
        {
            InitializeComponent();
            dgLoaiPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void frmPhong_Load(object sender, EventArgs e)
        {
            dgPhong.DataSource = bllphong.getphong();
            dgLoaiPhong.DataSource = bllloaiphong.getLoaiphong();
            cbLoaiphong.DataSource = bllloaiphong.getLoaiphong();
            cbLoaiphong.DisplayMember = "TENLOAIPHONG";
            cbLoaiphong.ValueMember = "IDLOAIPHONG";
            SetDefaultText();
            DoiTenCot();
        }

        private void SetDefaultText()
        {
            txtIDtimkiem.Text = "tìm kiếm...";
            txtIDtimkiem.ForeColor = Color.Gray; // Đặt màu chữ thành xám để phân biệt với dữ liệu thực
        }

        void DoiTenCot()
        {
            dgLoaiPhong.Columns["IDLOAIPHONG"].HeaderText = "ID LOẠI PHÒNG";
            dgLoaiPhong.Columns["TENLOAIPHONG"].HeaderText = "TÊN LOẠI PHÒNG";
            dgLoaiPhong.Columns["DONGIA"].HeaderText = "ĐƠN GIÁ";
            dgPhong.Columns["IDPHONG"].HeaderText = "ID PHÒNG";
            dgPhong.Columns["TENPHONG"].HeaderText = "TÊN LOẠI PHÒNG";
            dgPhong.Columns["IDLOAIPHONG"].HeaderText = "ID LOẠI PHÒNG";
            dgPhong.Columns["TRANGTHAI"].HeaderText = "TRẠNG THÁI";
            dgPhong.Columns["MOTA"].HeaderText = "MÔ TẢ";
            dgPhong.Columns["DONGIA"].HeaderText = "GIÁ 1 THÁNG";
            dgPhong.Columns["TENLOAIPHONG"].HeaderText = "TÊN LOẠI PHÒNG";
        }

        void xoatxt()
        {
            txtMaphong.Text = "";
            txtTenphong.Text = "";
            txtMoTa.Text = "";
            
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            
            if (txtTenphong.Text != "" && txtMoTa.Text != "")
            {
                if (int.TryParse(cbLoaiphong.SelectedValue.ToString(), out int IDloaiphong))
                {
                    
                    //tạo DTO
                    DTO_Phong p = new DTO_Phong(0, txtTenphong.Text, IDloaiphong, 0, txtMoTa.Text);
                    //Thêm
                    if (bllphong.themPhong(p))
                    {
                        MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgPhong.DataSource = bllphong.getphong(); // refresh datagridview
                        xoatxt();
                    }
                    else
                    {
                        MessageBox.Show("Thêm ko thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        xoatxt();
                    }
                }


            }
            else
            {
                MessageBox.Show("Xin hãy nhập đầy đủ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            
            // Kiểm tra nếu có chọn table rồi
            if (dgPhong.SelectedRows.Count > 0)
            {
                if (txtMaphong.Text != "" && txtTenphong.Text != "" && txtMoTa.Text != "")
                {
                    if (int.TryParse(cbLoaiphong.SelectedValue.ToString(), out int IDloaiphong))
                    {
                        // Lấy row hiện tại
                        DataGridViewRow row = dgPhong.SelectedRows[0];
                        int IDp = Convert.ToInt16(row.Cells[0].Value.ToString());

                        
                        //tạo DTO
                        DTO_Phong p = new DTO_Phong(IDp, txtTenphong.Text, IDloaiphong, txtMoTa.Text);

                        // Sửa
                        if (bllphong.suaPhong(p))
                        {
                            MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgPhong.DataSource = bllphong.getphong(); // refresh datagridview
                            xoatxt();
                        }
                        else
                        {
                            MessageBox.Show("Sửa ko thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            xoatxt();
                        }
                    }


                }
                else
                {
                    MessageBox.Show("Xin hãy nhập đầy đủ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Hãy chọn phòng muốn sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu có chọn table rồi
            if (dgPhong.SelectedRows.Count > 0)
            {

                // Lấy row hiện tại
                DataGridViewRow row = dgPhong.SelectedRows[0];
                int IDp = Convert.ToInt16(row.Cells[0].Value.ToString());

                // Xóa
                if (bllphong.xoaPhong(IDp))
                {
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgPhong.DataSource = bllphong.getphong(); // refresh datagridview
                    xoatxt();
                }
                else
                {
                    MessageBox.Show("Xóa ko thành công vì phòng có thể đang được thuê", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    xoatxt();
                }

            }
            else
            {
                MessageBox.Show("Hãy chọn phòng muốn xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (txtMaphong.Text == "" || txtTenphong.Text == "" || txtMoTa.Text == "")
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

        

        

        

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtIDtimkiem.Text);
                dgPhong.DataSource = bllphong.timkiemPhongID(id);
            }
            catch
            {
                string ten = txtIDtimkiem.Text;
                dgPhong.DataSource = bllphong.timkiemPhongTen(ten);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgPhong.DataSource = bllphong.getphong();
            xoatxt();
        }

        private void dgPhong_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int hangdoi = e.RowIndex;
                txtMaphong.Text = dgPhong[0, hangdoi].Value.ToString();
                txtTenphong.Text = dgPhong[1, hangdoi].Value.ToString();
                cbLoaiphong.Text = dgPhong[3, hangdoi].Value.ToString();
                txtMoTa.Text = dgPhong[6, hangdoi].Value.ToString();
            }
            catch (Exception ex)
            {

            }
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
