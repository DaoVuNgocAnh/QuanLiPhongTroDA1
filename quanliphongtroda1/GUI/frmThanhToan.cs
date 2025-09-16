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
    public partial class frmThanhToan : Form
    {
        BLL_CTHopDong bllcthopdong = new BLL_CTHopDong();
        BLL_ThanhToan bllThanhtoan = new BLL_ThanhToan();
        BLL_DichVu blldichvu = new BLL_DichVu();
        public frmThanhToan()
        {
            InitializeComponent();
            dgCTHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

       
        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            dgCTHopDong.DataSource = bllcthopdong.getChiTiet();
            cbIDCT.DataSource = bllcthopdong.getChitietchuaTT();
            cbIDCT.DisplayMember = "IDCHITIET";
            cbIDCT.ValueMember = "IDCHITIET";
            dgDichVuP.DataSource = blldichvu.getDichVuct(0);
            DoiTenCot();
        }

        void DoiTenCot()
        {
            dgCTHopDong.Columns["IDCHITIET"].HeaderText = "ID CHI TIẾT";
            dgCTHopDong.Columns["IDHOPDONG"].HeaderText = "ID HỢP ĐỒNG";
            dgCTHopDong.Columns["NGAYBATDAU"].HeaderText = "NGÀY BẮT ĐẦU";
            dgCTHopDong.Columns["NGAYKETTHUC"].HeaderText = "NGÀY KẾT THÚC";
            dgCTHopDong.Columns["DATHANHTOAN"].HeaderText = "ĐÃ THANH TOÁN";
            dgDichVuP.Columns["IDDICHVU"].HeaderText = "ID DỊCH VỤ";
            dgDichVuP.Columns["TENDICHVU"].HeaderText = "TÊN DỊCH VỤ";
            dgDichVuP.Columns["GIA1DONVI"].HeaderText = "GIÁ 1 ĐƠN VỊ";
            dgDichVuP.Columns["IDDICHVU"].HeaderText = "ID DỊCH VỤ";
            dgDichVuP.Columns["TONGTIEN"].HeaderText = "TỔNG TIỀN";
            dgDichVuP.Columns["DONVI"].HeaderText = "ĐƠN VỊ";
            
        }

        

        private void cbIDCT_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(cbIDCT.SelectedValue.ToString(), out int IDCT))
                {
                    dgDichVuP.DataSource = blldichvu.getDichVuct(IDCT);
                    dgLuachon.DataSource = bllThanhtoan.getCTcantim(IDCT);
                    // Chọn dòng đầu tiên và gọi sự kiện CellClick
                    if (dgLuachon.Rows.Count > 0)
                    {
                        dgLuachon.Rows[0].Selected = true;
                        dgLuachon.CurrentCell = dgLuachon.Rows[0].Cells[0];

                        // Gọi sự kiện CellClick
                        DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(0, 0);
                        dgLuachon_CellClick(dgLuachon, args);
                    }
                    TinhTongDV();
                    txtTongTien.Text = Convert.ToString(Convert.ToInt64(txtTienPhong.Text) + Convert.ToInt64(txtTienDichVu.Text));
                }
            }
            catch
            {

            }
        }

        private void TinhTongDV()
        {
            int sum = 0;
            txtTienDichVu.Text = "";
            // Duyệt qua tất cả các hàng trong DataGridView
            foreach (DataGridViewRow row in dgDichVuP.Rows)
            {
                // Kiểm tra xem giá trị của cột intColumn có phải là null không
                if (row.Cells["TONGTIEN"].Value != null)
                {
                    // Cộng giá trị của cột intColumn vào biến sum
                    sum += Convert.ToInt32(row.Cells["TONGTIEN"].Value);
                }
            }

            // Hiển thị kết quả tổng vào textBoxSum
            txtTienDichVu.Text = sum.ToString();
        }

        private void dgLuachon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int hangdoi = e.RowIndex;
            txtTenhd.Text = dgLuachon[1, hangdoi].Value.ToString();
            txtTenPhong.Text = dgLuachon[2, hangdoi].Value.ToString();
            txtNgayBatDau.Text = dgLuachon[3, hangdoi].Value.ToString();
            txtNgayKetThuc.Text = dgLuachon[4, hangdoi].Value.ToString();
            txtThangThue.Text = dgLuachon[5, hangdoi].Value.ToString();
            txtTienPhong.Text = dgLuachon[6, hangdoi].Value.ToString();
            txtTenKH.Text = dgLuachon[7, hangdoi].Value.ToString();
            txtSDT.Text = dgLuachon[8, hangdoi].Value.ToString();
            txtQuequan.Text = dgLuachon[9, hangdoi].Value.ToString();
            txtgiaP1t.Text = dgLuachon[10, hangdoi].Value.ToString();
        }

        private void btnThanhtoan_Click(object sender, EventArgs e)
        {
            if ( txtTenhd.Text != "" && txtTenPhong.Text != "" && txtThangThue.Text != "" && txtTienDichVu.Text != "" && txtTienPhong.Text != "" && txtTongTien.Text != "")
            {
                if ((int.TryParse(cbIDCT.SelectedValue.ToString(), out int idct)) && (DateTime.TryParse(txtNgayBatDau.Text, out DateTime ngaybatdau)) && (DateTime.TryParse(txtNgayKetThuc.Text, out DateTime ngayketthuc)))
                {
                    if ((int.TryParse(txtTienDichVu.Text,out int tiendv)) && (int.TryParse(txtTienPhong.Text,out int tienphong)) && (int.TryParse(txtTongTien.Text, out int tongtien)) && (int.TryParse(txtgiaP1t.Text, out int giap1t)))
                    {
                        //tạo DTO
                        DTO_ThanhToan tt = new DTO_ThanhToan(0, idct, txtTenhd.Text, txtTenPhong.Text, ngaybatdau, ngayketthuc, tiendv, tienphong, tongtien, txtGhiChu.Text, txtTenKH.Text, txtSDT.Text, txtQuequan.Text, giap1t);
                        //Thêm
                        if (bllThanhtoan.themLichsutt(tt))
                        {                         
                            if(MessageBox.Show("Thanh toán chi tiết hóa đơn thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                            {
                                blldichvu.xoaDichVuTheoCT(idct);
                                bllThanhtoan.suaTT_dathanhtoan(idct);
                                xoatxt();
                                dgCTHopDong.DataSource = bllcthopdong.getChiTiet();
                                dgDichVuP.DataSource = blldichvu.getDichVuct(0);
                                cbIDCT.DataSource = bllcthopdong.getChitietchuaTT();
                            }                           
                        }
                        else
                        {
                            MessageBox.Show("Thêm ko thành công");
                        }
                    }

                }


            }
            else
            {
                MessageBox.Show("Hãy chọn id chi tiết muốn thanh toán");
            }
        }

        void xoatxt()
        {
            txtTenhd.Text = "";
            txtTenPhong.Text = "";
            txtNgayBatDau.Text = "";
            txtNgayKetThuc.Text = "";
            txtThangThue.Text = "";
            txtTienPhong.Text = "";
            txtGhiChu.Text = "";
            txtgiaP1t.Text = "";
            txtQuequan.Text = "";
            txtSDT.Text = "";
            txtTenKH.Text = "";
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
