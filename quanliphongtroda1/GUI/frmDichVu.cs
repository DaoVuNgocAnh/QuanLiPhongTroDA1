using BLL;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace GUI
{
    public partial class frmDichVu : Form
    {
        BLL_DichVu blldichvu = new BLL_DichVu();
        BLL_CTHopDong bllctHopDong = new BLL_CTHopDong();
        public frmDichVu()
        {
            InitializeComponent();
            dgdichvu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            cbCTHD.DataSource = bllctHopDong.getChitietchuaTT();
            cbCTHD.DisplayMember = "IDCHITIET";
            cbCTHD.ValueMember = "IDCHITIET";
        }

        private void frmDichVu_Load(object sender, EventArgs e)
        {
            dgdichvu.DataSource = blldichvu.getDichVu();
            DoiTenCot();
        }

        void DoiTenCot()
        {
            dgdichvu.Columns["IDDICHVU"].HeaderText = "ID DỊCH VỤ";
            dgdichvu.Columns["TENDICHVU"].HeaderText = "TÊN DỊCH VỤ";
            dgdichvu.Columns["IDCHITIET"].HeaderText = "ID CHI TIẾT";
            dgdichvu.Columns["GIA1DONVI"].HeaderText = "GIÁ 1 ĐƠN VỊ";
            dgdichvu.Columns["CS_CU"].HeaderText = "CHỈ SỐ CŨ";
            dgdichvu.Columns["CS_MOI"].HeaderText = "CHỈ SỐ MỚI";
            dgdichvu.Columns["TONGTIEN"].HeaderText = "TỔNG TIỀN";
            dgdichvu.Columns["DONVI"].HeaderText = "ĐƠN VỊ";
            
        }

        void xoatxt()
        {
            txtIDDichVu.Text = "";
            txtTenDichVu.Text = "";
            txtGia1DV.Text = "";
            txtTongTien.Text = "";
            txtCS_Cu.Text = "";
            txtCS_Moi.Text = "";
            txtDViTinh.Text = "";            
        }
        public void tinhtong()
        {
            try
            {
                float tong = ((Convert.ToInt64(txtCS_Moi.Text) - Convert.ToInt64(txtCS_Cu.Text)) * Convert.ToInt64(txtGia1DV.Text));
                txtTongTien.Text = Convert.ToString(tong);
            }
            catch
            {
                
                
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if ( txtTenDichVu.Text == "" || txtGia1DV.Text == "" || txtDViTinh.Text == "" ||  txtCS_Cu.Text == "" ||txtCS_Moi.Text == "")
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

        private void btnTinh_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt64(txtCS_Moi.Text) < 0 || Convert.ToInt64(txtCS_Cu.Text) < 0 || Convert.ToInt64(txtGia1DV.Text) < 0)
                {
                    txtCS_Cu.Text = "";
                    txtCS_Moi.Text = "";
                    txtGia1DV.Text = "";
                    MessageBox.Show("Chỉ số hoặc giá tiền không thể là số âm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if ((Convert.ToInt64(txtCS_Moi.Text) - Convert.ToInt64(txtCS_Cu.Text) <= 0))
                    {
                        txtCS_Cu.Text = "";
                        txtCS_Moi.Text = "";
                        MessageBox.Show("Chỉ số mới không được nhỏ hơn hoặc bằng chỉ số cũ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        tinhtong();
                    }
                }
            }
            catch
            {

            }
        }

       

        private void txtGia1DV_TextChanged(object sender, EventArgs e)
        {
                txtTongTien.Text = "";
        }

        private void txtCS_Cu_TextChanged(object sender, EventArgs e)
        {
            txtTongTien.Text = "";
        }

        private void txtCS_Moi_TextChanged(object sender, EventArgs e)
        {
            txtTongTien.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenDichVu.Text != "" && txtGia1DV.Text != "" && txtDViTinh.Text != "" && txtCS_Cu.Text != "" && txtCS_Moi.Text != "" && txtTongTien.Text != "")
            {

                if (float.TryParse(txtGia1DV.Text, out float g) && int.TryParse(txtCS_Cu.Text, out int cs_cu) && int.TryParse(txtCS_Moi.Text, out int cs_moi) && float.TryParse(txtTongTien.Text, out float tongtien))
                {
                    if (int.TryParse(cbCTHD.SelectedValue.ToString(), out int idct))
                    {
                        //tạo DTO
                        DTO_DichVu dv = new DTO_DichVu(0, txtTenDichVu.Text, idct, g, cs_cu, cs_moi, tongtien, txtDViTinh.Text);
                        //Thêm
                        if (blldichvu.themDichVu(dv))
                        {
                            MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgdichvu.DataSource = blldichvu.getDichVu(); // refresh datagridview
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
                    MessageBox.Show("Vui lòng nhập giá dịch vụ hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (dgdichvu.SelectedRows.Count > 0)
            {
                if (txtIDDichVu.Text != "" && txtTenDichVu.Text != "" && txtGia1DV.Text != "" && txtDViTinh.Text != "" && txtCS_Cu.Text != "" && txtCS_Moi.Text != "" && txtTongTien.Text != "")
                {
                    if (float.TryParse(txtGia1DV.Text, out float g) && int.TryParse(txtCS_Cu.Text, out int cs_cu) && int.TryParse(txtCS_Moi.Text, out int cs_moi) && float.TryParse(txtTongTien.Text, out float tongtien))
                    {
                        if (int.TryParse(cbCTHD.SelectedValue.ToString(), out int idct))
                        {
                            // Lấy row hiện tại
                            DataGridViewRow row = dgdichvu.SelectedRows[0];
                            int IDdv = Convert.ToInt16(row.Cells[0].Value.ToString());

                            // Tạo DTo
                            DTO_DichVu dv = new DTO_DichVu(IDdv, txtTenDichVu.Text, idct, g, cs_cu, cs_moi, tongtien, txtDViTinh.Text); // Vì ID tự tăng nên để ID số gì cũng dc

                            // Sửa
                            if (blldichvu.suaDichVu(dv))
                            {
                                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                dgdichvu.DataSource = blldichvu.getDichVu(); // refresh datagridview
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
                        MessageBox.Show("Vui lòng nhập số giá trị hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else
                {
                    MessageBox.Show("Xin hãy nhập đầy đủ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Hãy chọn loại dịch vụ muốn sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu có chọn table rồi
            if (dgdichvu.SelectedRows.Count > 0)
            {

                // Lấy row hiện tại
                DataGridViewRow row = dgdichvu.SelectedRows[0];
                int IDdv = Convert.ToInt16(row.Cells[0].Value.ToString());

                // Xóa
                if (blldichvu.xoaDichVu(IDdv))
                {
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgdichvu.DataSource = blldichvu.getDichVu(); // refresh datagridview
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
            try
            {
                int id = Convert.ToInt32(txtTK.Text);
                dgdichvu.DataSource = blldichvu.timkiemDichVuID(id);
            }
            catch
            {
                string ten = txtTK.Text;
                dgdichvu.DataSource = blldichvu.timkiemDichVuTen(ten);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgdichvu.DataSource = blldichvu.getDichVu();
            xoatxt();
        }

        private void dgdichvu_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int hangdoi = e.RowIndex;
                txtIDDichVu.Text = dgdichvu[0, hangdoi].Value.ToString();
                txtTenDichVu.Text = dgdichvu[1, hangdoi].Value.ToString();
                txtGia1DV.Text = dgdichvu[3, hangdoi].Value.ToString();
                txtCS_Cu.Text = dgdichvu[4, hangdoi].Value.ToString();
                txtCS_Moi.Text = dgdichvu[5, hangdoi].Value.ToString();
                txtTongTien.Text = dgdichvu[6, hangdoi].Value.ToString();
                txtDViTinh.Text = dgdichvu[7, hangdoi].Value.ToString();
            }
            catch
            {

            }
        }
    }
}
