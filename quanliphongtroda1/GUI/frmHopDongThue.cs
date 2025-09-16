using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GUI
{
    public partial class frmHopDongThue : Form
    {
        BLL_HopDongThue bllhopdongthue = new BLL_HopDongThue();
        BLL_KhachHang bllkhachhang = new BLL_KhachHang();
        BLL_Phong bllphong = new BLL_Phong();

        public frmHopDongThue()
        {
            InitializeComponent();
            dgHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgCTHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void frmHopDongThue_Load(object sender, EventArgs e)
        {
            dgHopDong.DataSource = bllhopdongthue.getHopDongThue();
            dgCTHopDong.DataSource = bllcthopdong.getChiTiet();
            cbTenkh.DataSource = bllkhachhang.getKhachHang();
            cbTenkh.DisplayMember = "TENKHACHHANG";
            cbTenkh.ValueMember = "IDKHACHHANG";
            cbTenPhong.DataSource = bllphong.getphong();
            cbTenPhong.DisplayMember = "TENPHONG";
            cbTenPhong.ValueMember = "IDPHONG";
            DoiTenCot();
        }

        void DoiTenCot()
        {
            dgCTHopDong.Columns["IDCHITIET"].HeaderText = "ID CHI TIẾT";
            dgCTHopDong.Columns["IDHOPDONG"].HeaderText = "ID HỢP ĐỒNG";
            dgCTHopDong.Columns["NGAYBATDAU"].HeaderText = "NGÀY BẮT ĐẦU";
            dgCTHopDong.Columns["NGAYKETTHUC"].HeaderText = "NGÀY KẾT THÚC";
            dgCTHopDong.Columns["DATHANHTOAN"].HeaderText = "ĐÃ THANH TOÁN";
            dgHopDong.Columns["IDHOPDONG"].HeaderText = "ID HỢP ĐỒNG";
            dgHopDong.Columns["TENHOPDONG"].HeaderText = "TÊN HỢP ĐỒNG";
            dgHopDong.Columns["IDPHONG"].HeaderText = "ID PHÒNG";
            dgHopDong.Columns["IDKHACHHANG"].HeaderText = "ID KHÁCH HÀNG";
            dgHopDong.Columns["DATCOC"].HeaderText = "ĐẶT CỌC";
            dgHopDong.Columns["GHICHU"].HeaderText = "GHI CHÚ";
            dgHopDong.Columns["TENPHONG"].HeaderText = "TÊN PHÒNG";
            dgHopDong.Columns["TENKHACHHANG"].HeaderText = "TÊN KHÁCH HÀNG";
        }
        
        

        void xoatxt()
        {
            txtMaHD.Text = "";
            txtTenHD.Text = "";
            txtDatcoc.Text = "";
            txtGhiChu.Text = "";
            lableMa.Text = "";
        }

        
        private void btnXacNhanXongHD_Click(object sender, EventArgs e)
        {
            // Giá trị cần đếm
            string valueToCount = "Chưa thanh toán";
            // Tên cột cần đếm giá trị
            string columnName = "dathanhtoan";

            // Đếm số lần xuất hiện của giá trị trong cột
            int count = dgCTHopDong.Rows
                .Cast<DataGridViewRow>()
                .Count(row => row.Cells[columnName].Value?.ToString() == valueToCount);

            if (dgHopDong.SelectedRows.Count > 0)
            {
                // Lấy row hiện tại
                DataGridViewRow row = dgHopDong.SelectedRows[0];
                int IDhd = Convert.ToInt16(row.Cells[0].Value.ToString());
                if(count == 0)
                {
                    bllphong.suaTT_chuathue(IDhd);
                    bllcthopdong.xoaCTHDtheoIDhd(IDhd);
                    // Xóa
                    if (bllhopdongthue.xoaHopDong(IDhd))
                    {
                        MessageBox.Show("hoàn thành hợp đồng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dgHopDong.DataSource = bllhopdongthue.getHopDongThue(); // refresh datagridview
                        dgCTHopDong.DataSource = bllcthopdong.getChiTiet();
                        xoatxt();
                    }
                    
                }
                else
                {
                    MessageBox.Show("Vẫn còn chi tiết hợp đồng chưa thanh toán, không thể hoàn thành hợp đồng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                

            }
            else
            {
                MessageBox.Show("Hãy chọn hợp đồng muốn xác nhận hoàn thành", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private int DemSoHangCoGiaTri(DataGridView dataGridView, object valueToCount)
        {
            int count = 0;

            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.Equals(valueToCount))
                    {
                        count++;
                        break; // Bỏ qua các ô khác trong hàng nếu đã tìm thấy giá trị cần đếm
                    }
                }
            }
            return count;
        }

        

        BLL_CTHopDong bllcthopdong = new BLL_CTHopDong();
        int id;

        

        

        

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (txtMaHD.Text == "" || txtTenHD.Text == "" || txtDatcoc.Text =="" || txtGhiChu.Text == "")
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnXacNhanXongHD.Enabled = false;
            }
            else
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                btnXacNhanXongHD.Enabled = true;
            }
        }

        

        

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTenHD.Text != "" && txtDatcoc.Text != "" && txtGhiChu.Text != "")
            {
                if (int.TryParse(cbTenPhong.SelectedValue.ToString(), out int idphong))
                {
                    if ((int.TryParse(cbTenkh.SelectedValue.ToString(), out int idkhach)) && (int.TryParse(txtDatcoc.Text, out int datcoc)))
                    {
                        int soLuongHang = DemSoHangCoGiaTri(dgHopDong, idphong);
                        if (soLuongHang < 1)
                        {
                            //tạo DTO
                            DTO_HopDongThue hdt = new DTO_HopDongThue(0, txtTenHD.Text, idphong, idkhach, datcoc, txtGhiChu.Text);
                            //Thêm
                            if (bllhopdongthue.themHopDongThue(hdt))
                            {
                                MessageBox.Show("Thêm thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                bllphong.suaTT_dathue(idphong);
                                dgHopDong.DataSource = bllhopdongthue.getHopDongThue(); // refresh datagridview
                                xoatxt();                                                      

                            }
                            else
                            {
                                MessageBox.Show("Thêm ko thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Phòng này đã có người thuê ở hợp đồng khác, vui lòng chọn phòng khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Vui lòng nhập số tiền vào ô tiền đặt cọc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (dgHopDong.SelectedRows.Count > 0)
            {
                if (txtMaHD.Text != "" && txtTenHD.Text != "" && txtGhiChu.Text != "")
                {
                    if (int.TryParse(cbTenPhong.SelectedValue.ToString(), out int IDphong))
                    {
                        if ((int.TryParse(cbTenkh.SelectedValue.ToString(), out int idkhach)) && (int.TryParse(txtDatcoc.Text, out int datcoc)))
                        {
                            // Lấy row hiện tại
                            DataGridViewRow row = dgHopDong.SelectedRows[0];
                            int IDp = Convert.ToInt16(row.Cells[0].Value.ToString());
                            //tạo DTO
                            DTO_HopDongThue hdt = new DTO_HopDongThue(IDp, txtTenHD.Text, IDphong, idkhach, datcoc, txtGhiChu.Text);

                            // Sửa
                            if (bllhopdongthue.suaHopDongThue(hdt))
                            {
                                MessageBox.Show("Sửa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                dgHopDong.DataSource = bllhopdongthue.getHopDongThue(); // refresh datagridview
                                xoatxt();
                            }
                            else
                            {
                                MessageBox.Show("Sửa ko thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Vui lòng nhập số tiền vào ô tiền đặt cọc", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (dgHopDong.SelectedRows.Count > 0)
            {
                // Lấy row hiện tại
                DataGridViewRow row = dgHopDong.SelectedRows[0];
                int IDhd = Convert.ToInt16(row.Cells[0].Value.ToString());

                bllphong.suaTT_chuathue(IDhd);
                // Xóa
                if (bllhopdongthue.xoaHopDong(IDhd))
                {
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgHopDong.DataSource = bllhopdongthue.getHopDongThue(); // refresh datagridview
                    xoatxt();
                }
                else
                {
                    MessageBox.Show("Xóa ko thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            else
            {
                MessageBox.Show("Hãy chọn phòng muốn xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnThemCT_Click(object sender, EventArgs e)
        {
            frmChiTietHD frmCT = new frmChiTietHD();
            frmCT.FormClosed += new FormClosedEventHandler(frmCT_FormClosed);
            frmCT.ShowDialog();
        }

        private void frmCT_FormClosed(object sender, FormClosedEventArgs e)
        {
            xoatxt();
            dgCTHopDong.DataSource = bllcthopdong.getChiTiet();

        }
        private void btnLammoi_Click(object sender, EventArgs e)
        {
            dgHopDong.DataSource = bllhopdongthue.getHopDongThue();
            dgCTHopDong.DataSource = bllcthopdong.getChiTiet();
        }

        private void btnAddkhachhang_Click(object sender, EventArgs e)
        {
            frmKhachHang frmkh = new frmKhachHang();
            frmkh.FormClosed += new FormClosedEventHandler(frmkh_FormClosed);
            frmkh.ShowDialog();
        }

        private void frmkh_FormClosed(object sender, FormClosedEventArgs e)
        {
            xoatxt();
            cbTenkh.DataSource = bllkhachhang.getKhachHang();
            cbTenkh.Text = "";
            cbTenkh.DisplayMember = "TENKHACHHANG";
            cbTenkh.ValueMember = "IDKHACHHANG";
            
        }

        private void dgHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int hangdoi = e.RowIndex;
                txtMaHD.Text = dgHopDong[0, hangdoi].Value.ToString();
                txtTenHD.Text = dgHopDong[1, hangdoi].Value.ToString();
                cbTenPhong.Text = dgHopDong[3, hangdoi].Value.ToString();
                cbTenkh.Text = dgHopDong[5, hangdoi].Value.ToString();
                txtDatcoc.Text = dgHopDong[6, hangdoi].Value.ToString();
                txtGhiChu.Text = dgHopDong[7, hangdoi].Value.ToString();
                lableMa.Text = dgHopDong[0, hangdoi].Value.ToString();

                id = Convert.ToInt16(lableMa.Text);
                dgCTHopDong.DataSource = bllcthopdong.getChiTietHD(id);
                dgCTHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch
            {

            }
        }
    }
}
