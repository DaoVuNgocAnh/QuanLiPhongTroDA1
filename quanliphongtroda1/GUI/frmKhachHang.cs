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
using System.Text.RegularExpressions;

namespace GUI
{
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }
        
        BLL_KhachHang bllkhachhang = new BLL_KhachHang();
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            dgKhachhang.DataSource = bllkhachhang.getKhachHang();
            DoiTenCot();
        }
        void DoiTenCot()
        {
            dgKhachhang.Columns["IDKHACHHANG"].HeaderText = "ID KHÁCH HÀNG";
            dgKhachhang.Columns["TENKHACHHANG"].HeaderText = "TÊN KHÁCH HÀNG";
            dgKhachhang.Columns["NGAYSINH"].HeaderText = "NGÀY SINH";
            dgKhachhang.Columns["GIOITINH"].HeaderText = "GIỚI TÍNH";
            dgKhachhang.Columns["QUEQUAN"].HeaderText = "QUÊ QUÁN";
        }
        void xoatxt()
        {
            txtMaKH.Text = "";
            txtTenKH.Text = "";
            txtgt.Text = "";
            txtQueQuan.Text = "";
            txtSDT.Text = "";
            rbGT_Nam.Checked = false;
            rbGT_Nu.Checked = false;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            int gt = -1; // Gán giá trị mặc định cho biến gt
            if (txtTenKH.Text != "" && txtQueQuan.Text != "")
            {
                if (DateTime.TryParse(dtpNgaySinh.Value.ToString(), out DateTime ngaysinh))
                {
                    if (rbGT_Nam.Checked == true)
                    {
                        gt = 1;
                    }
                    else if (rbGT_Nu.Checked == true)
                    {
                        gt = 0;
                    }

                    // Kiểm tra xem gt đã được gán giá trị chưa trước khi sử dụng
                    if (gt != -1)
                    {
                        string phoneNumber = txtSDT.Text;
                        if (IsValidPhoneNumber(phoneNumber))
                        {
                            //tạo DTO
                            DTO_KhachHang kh = new DTO_KhachHang(0, txtTenKH.Text, ngaysinh, gt, txtQueQuan.Text, phoneNumber);
                            //Thêm
                            if (bllkhachhang.themKhachHang(kh))
                            {
                                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                dgKhachhang.DataSource = bllkhachhang.getKhachHang(); // refresh datagridview
                                xoatxt();
                            }
                            else
                            {
                                MessageBox.Show("Thêm không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                xoatxt();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Số điện thoại không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng chọn giới tính", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            int gt = 1;
            // Kiểm tra nếu có chọn table rồi
            if (dgKhachhang.SelectedRows.Count > 0)
            {
                if (txtMaKH.Text != "" && txtTenKH.Text != "" && txtQueQuan.Text != "")
                {
                    if (DateTime.TryParse(dtpNgaySinh.Value.ToString(), out DateTime ngaysinh))
                    {
                        string phoneNumber = txtSDT.Text;
                        if (IsValidPhoneNumber(phoneNumber))
                        {
                            // Lấy row hiện tại
                            DataGridViewRow row = dgKhachhang.SelectedRows[0];
                            int IDp = Convert.ToInt16(row.Cells[0].Value.ToString());

                            if (rbGT_Nam.Checked == true)
                            {
                                gt = 1;
                            }
                            else if (rbGT_Nu.Checked == true)
                            {
                                gt = 0;
                            }
                            //tạo DTO
                            // Kiểm tra xem gt đã được gán giá trị chưa trước khi sử dụng
                            if (gt != -1)
                            {
                                //tạo DTO
                                DTO_KhachHang kh = new DTO_KhachHang(IDp, txtTenKH.Text, ngaysinh, gt, txtQueQuan.Text, phoneNumber);
                                //Thêm
                                if (bllkhachhang.suaKhachHang(kh))
                                {
                                    MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    dgKhachhang.DataSource = bllkhachhang.getKhachHang(); // refresh datagridview
                                    xoatxt();
                                }
                                else
                                {
                                    MessageBox.Show("Sửa không thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    xoatxt();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Vui lòng chọn giới tính", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Số điện thoại không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Hãy chọn khách hàng muốn sửa thông tin", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool IsValidPhoneNumber(string phoneNumber)
        {
            // Kiểm tra số điện thoại với Regex (VD: Số điện thoại Việt Nam 10-11 số)
            string pattern = @"^(0[3|5|7|8|9])+([0-9]{8})$";
            Regex regex = new Regex(pattern);
            return regex.IsMatch(phoneNumber);
        }

        

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (txtMaKH.Text == "" || txtTenKH.Text == "" || txtQueQuan.Text == "" || txtSDT.Text == "")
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

        

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu có chọn table rồi
            if (dgKhachhang.SelectedRows.Count > 0)
            {

                // Lấy row hiện tại
                DataGridViewRow row = dgKhachhang.SelectedRows[0];
                int IDkh = Convert.ToInt16(row.Cells[0].Value.ToString());

                // Xóa
                if (bllkhachhang.xoaKhachHang(IDkh))
                {
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgKhachhang.DataSource = bllkhachhang.getKhachHang(); // refresh datagridview
                    xoatxt();
                }
                else
                {
                    MessageBox.Show("Xóa ko thành công vì thông tin khách hàng này đang được sử dụng ở chức năng khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    xoatxt();
                }

            }
            else
            {
                MessageBox.Show("Hãy chọn phòng muốn xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txttk.Text);
                dgKhachhang.DataSource = bllkhachhang.timkiemKhachhangID(id);
            }
            catch
            {
                string ten = txttk.Text;
                dgKhachhang.DataSource = bllkhachhang.timkiemKhachhangTen(ten);
            }
        }

        

        

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgKhachhang.DataSource = bllkhachhang.getKhachHang();
            xoatxt();
        }

        private void dgKhachhang_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int hangdoi = e.RowIndex;
                txtMaKH.Text = dgKhachhang[0, hangdoi].Value.ToString();
                txtTenKH.Text = dgKhachhang[1, hangdoi].Value.ToString();
                dtpNgaySinh.Value = Convert.ToDateTime(dgKhachhang[2, hangdoi].Value.ToString());
                txtQueQuan.Text = dgKhachhang[4, hangdoi].Value.ToString();
                txtgt.Text = dgKhachhang[3, hangdoi].Value.ToString();
                txtSDT.Text = dgKhachhang[5, hangdoi].Value.ToString();
                if (txtgt.Text == "NAM") // So sánh với 1
                {
                    rbGT_Nam.Checked = true;
                }
                else
                {
                    rbGT_Nu.Checked = true;
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}
