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

namespace GUI
{
    public partial class frmChiTietHD : Form
    {
        BLL_CTHopDong bllCthopdong = new BLL_CTHopDong();
        BLL_HopDongThue bllhopdong = new BLL_HopDongThue();
        public frmChiTietHD()
        {
            InitializeComponent();
            cbHopDong.DataSource = bllhopdong.getHopDongThue();
            cbHopDong.DisplayMember = "TENHOPDONG";
            cbHopDong.ValueMember = "IDHOPDONG";
            dgCTHopDong.DataSource = bllCthopdong.getChiTiet();
            dgCTHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today.AddMonths(1);

        }
        private void frmChiTietHD_Load(object sender, EventArgs e)
        {
            DoiTenCot();
        }
        void DoiTenCot()
        {
            dgCTHopDong.Columns["IDCHITIET"].HeaderText = "ID CHI TIẾT";
            dgCTHopDong.Columns["IDHOPDONG"].HeaderText = "ID HỢP ĐỒNG";
            dgCTHopDong.Columns["NGAYBATDAU"].HeaderText = "NGÀY BẮT ĐẦU";
            dgCTHopDong.Columns["NGAYKETTHUC"].HeaderText = "NGÀY KẾT THÚC";
            dgCTHopDong.Columns["DATHANHTOAN"].HeaderText = "TRẠNG THÁI";
        }
        void xoatxt()
        {
            txtIDCT.Text = "";
            cbHopDong.SelectedIndex = -1;
        }
        private void btnThoat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

       
        

        

        private void btnThem_Click(object sender, EventArgs e)
        {

            if (DateTime.TryParse(dtpTuNgay.Value.ToString(), out DateTime tungay) && DateTime.TryParse(dtpDenNgay.Value.ToString(), out DateTime denngay))
            {
                if (int.TryParse(cbHopDong.SelectedValue.ToString(), out int idHD))
                {
                    // Kiểm tra nếu giá trị của dateTimePicker2 không lớn hơn dateTimePicker1 ít nhất 1 tháng
                    if (dtpDenNgay.Value < dtpTuNgay.Value.AddMonths(1))
                    {
                        // Đặt lại giá trị của dateTimePicker2 thành dateTimePicker1 + 1 tháng
                        dtpDenNgay.Value = dtpTuNgay.Value.AddMonths(1);
                        MessageBox.Show("Lưu ý: ngày bắt thuê kết thúc phải nhỏ hơn ngày bắt đầu thuê ít nhất 1 tháng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        //tạo DTO
                        DTO_CTHopDong cthd = new DTO_CTHopDong(0, idHD, tungay, denngay, 0);
                        //Thêm
                        if (bllCthopdong.themCTHopDong(cthd))
                        {
                            MessageBox.Show("Thêm thành công");
                            dgCTHopDong.DataSource = bllCthopdong.getChiTiet(); // refresh datagridview
                            xoatxt();
                        }
                        else
                        {
                            MessageBox.Show("Thêm không thành công");
                            xoatxt();
                        }
                    }

                    
                }

            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu có chọn table rồi
            if (dgCTHopDong.SelectedRows.Count > 0)
            {
                if (txtIDCT.Text != "")
                {
                    if (int.TryParse(cbHopDong.SelectedValue.ToString(), out int IDhopdong))
                    {
                        if ((DateTime.TryParse(dtpTuNgay.Value.ToString(), out DateTime tungay)) && (DateTime.TryParse(dtpDenNgay.Value.ToString(), out DateTime denngay)))
                        {
                            // Kiểm tra nếu giá trị của dateTimePicker2 không lớn hơn dateTimePicker1 ít nhất 1 tháng
                            if (dtpDenNgay.Value < dtpTuNgay.Value.AddMonths(1))
                            {
                                // Đặt lại giá trị của dateTimePicker2 thành dateTimePicker1 + 1 tháng
                                dtpDenNgay.Value = dtpTuNgay.Value.AddMonths(1);
                                MessageBox.Show("Lưu ý: ngày bắt thuê kết thúc phải nhỏ hơn ngày bắt đầu thuê ít nhất 1 tháng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                // Lấy row hiện tại
                                DataGridViewRow row = dgCTHopDong.SelectedRows[0];
                                int IDct = Convert.ToInt16(row.Cells[0].Value.ToString());
                                //tạo DTO
                                DTO_CTHopDong cthd = new DTO_CTHopDong(IDct, IDhopdong, tungay, denngay, 0);

                                // Sửa
                                if (bllCthopdong.suaCTHopDong(cthd))
                                {
                                    MessageBox.Show("Sửa thành công");
                                    dgCTHopDong.DataSource = bllCthopdong.getChiTiet(); // refresh datagridview
                                    xoatxt();
                                }
                                else
                                {
                                    MessageBox.Show("Sửa ko thành công");
                                    xoatxt();
                                }
                            }
                           
                        }
                        else
                        {
                            MessageBox.Show("Vui lòng nhập số tiền vào ô tiền đặt cọc");
                        }
                    }


                }
                else
                {
                    MessageBox.Show("Xin hãy nhập đầy đủ");
                }
            }
            else
            {
                MessageBox.Show("Hãy chọn chi tiết hợp đồng muốn sửa");
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtIDtk.Text);
                dgCTHopDong.DataSource = bllCthopdong.timkiemCTID(id);
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm đúng định dạng");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgCTHopDong.SelectedRows.Count > 0)
            {

                // Lấy row hiện tại
                DataGridViewRow row = dgCTHopDong.SelectedRows[0];
                int IDct = Convert.ToInt16(row.Cells[0].Value.ToString());


                // Xóa
                if (bllCthopdong.xoaCTHopDong(IDct))
                {
                    MessageBox.Show("Xóa thành công");
                    dgCTHopDong.DataSource = bllCthopdong.getChiTiet(); // refresh datagridview
                    xoatxt();
                }
                else
                {
                    MessageBox.Show("Xóa ko thành công");
                    xoatxt();
                }

            }
            else
            {
                MessageBox.Show("Hãy chọn chi tiết hợp đồng muốn xóa");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgCTHopDong.DataSource = bllCthopdong.getChiTiet();
            xoatxt();
        }

        

        

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (txtIDCT.Text == "" )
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

        private void dgCTHopDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int hangdoi = e.RowIndex;
                txtIDCT.Text = dgCTHopDong[0, hangdoi].Value.ToString();
                dtpTuNgay.Value = Convert.ToDateTime(dgCTHopDong[2, hangdoi].Value.ToString());
                dtpDenNgay.Value = Convert.ToDateTime(dgCTHopDong[3, hangdoi].Value.ToString());

            }
            catch
            {

            }
        }
    }
}
