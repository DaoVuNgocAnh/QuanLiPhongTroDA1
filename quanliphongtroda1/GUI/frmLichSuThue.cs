using BLL;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XuatBaoCaoWordBangMailMergeAspose;

namespace GUI
{
    public partial class frmLichSuThue : Form
    {
        BLL_LichSuThanhToan blllichsu = new BLL_LichSuThanhToan();
        public string idct { get; set; }
        public string tenhd { get; set; }
        public string tenphong { get; set; }
        public string ngaybd { get; set; }
        public string ngaykt { get; set; }
        public string tiendv { get; set; }
        public string tienphong { get; set; }
        public string tongtien { get; set; }
        public string ghichu { get; set; }
        public string tenkh { get; set; }
        public string sdt { get; set; }
        public string quequan { get; set; }
        public string giaP1t { get; set; }
        public frmLichSuThue()
        {
            InitializeComponent();
           
        }

       

        private void frmLichSuThue_Load(object sender, EventArgs e)
        {
            // Thiết lập LicenseContext cho EPPlus
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            dgLichSuThanhToan.DataSource = blllichsu.getLichSu();
            TinhTongDV();
            DoiTenCot();
        }
        
        void DoiTenCot()
        {
            dgLichSuThanhToan.Columns["IDTHANHTOAN"].HeaderText = "ID THANH TOÁN";
            dgLichSuThanhToan.Columns["IDCHITIET"].HeaderText = "ID CHI TIẾT";
            dgLichSuThanhToan.Columns["TENHOPDONG"].HeaderText = "TÊN HỢP ĐỒNG";
            dgLichSuThanhToan.Columns["TENPHONG"].HeaderText = "TÊN PHÒNG";
            dgLichSuThanhToan.Columns["NGAYBATDAU"].HeaderText = "NGÀY BẮT ĐẦU";
            dgLichSuThanhToan.Columns["NGAYKETTHUC"].HeaderText = "NGÀY KẾT THÚC";
            dgLichSuThanhToan.Columns["TIENDICHVU"].HeaderText = "TIỀN DỊCH VỤ";
            dgLichSuThanhToan.Columns["TIENPHONG"].HeaderText = "TIỀN PHÒNG";
            dgLichSuThanhToan.Columns["TONGTIEN"].HeaderText = "TỔNG TIỀN";
            dgLichSuThanhToan.Columns["GHICHU"].HeaderText = "GHI CHÚ";
            dgLichSuThanhToan.Columns["TENKHACHHANG"].HeaderText = "TÊN KHÁCH HÀNG";
            dgLichSuThanhToan.Columns["SDT"].HeaderText = "SĐT";
            dgLichSuThanhToan.Columns["QUEQUAN"].HeaderText = "QUÊ QUÁN";
            dgLichSuThanhToan.Columns["DONGIA"].HeaderText = "GIÁ PHÒNG 1 THÁNG";
        }

        

        

        private void TinhTongDV()
        {
            int TIENDV = 0;
            int TIENPHONG = 0;
            txtTienDV.Text = "";
            // Duyệt qua tất cả các hàng trong DataGridView
            foreach (DataGridViewRow row in dgLichSuThanhToan.Rows)
            {
                // Kiểm tra xem giá trị của cột intColumn có phải là null không
                if (row.Cells["TIENDICHVU"].Value != null)
                {
                    // Cộng giá trị của cột intColumn vào biến sum
                    TIENDV += Convert.ToInt32(row.Cells["TIENDICHVU"].Value);
                }
                if(row.Cells["TIENPHONG"].Value != null)
                {
                    TIENPHONG += Convert.ToInt32(row.Cells["TIENPHONG"].Value);
                }
            }

            // Hiển thị kết quả tổng vào textBoxSum
            txtTienDV.Text = TIENDV.ToString();
            txtTienPhong.Text = TIENPHONG.ToString();
            txtTong.Text = Convert.ToString(Convert.ToInt32(txtTienDV.Text) + Convert.ToInt32(txtTienPhong.Text));
        }

        private void ExportToExcel(DataGridView dataGridView, string filePath)
        {
            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Sheet1");

                // Thêm nội dung giới thiệu vào đầu file
                worksheet.Cells["A1"].Value = "Báo cáo dữ liệu lịch sử thanh toán";
                worksheet.Cells["A2"].Value = "Ngày tạo: " + DateTime.Now.ToString("dd/MM/yyyy");
                worksheet.Cells["A3"].Value = "Người tạo: ADMIN";
                worksheet.Cells["A4"].Value = "Dữ liệu chi tiết:";
                worksheet.Cells["A6"].Value = "Tiền dịch vụ: " + txtTienDV.Text + "              Tiền phòng: " + txtTienPhong.Text + "                Tổng tiền: " + txtTong.Text;
                // Xuất tiêu đề cột (bắt đầu từ hàng 7)
                for (int i = 1; i <= dataGridView.Columns.Count; i++)
                {
                    worksheet.Cells[7, i].Value = dataGridView.Columns[i - 1].HeaderText;
                }

                // Xuất dữ liệu hàng (bắt đầu từ hàng 8)
                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    for (int j = 0; j < dataGridView.Columns.Count; j++)
                    {
                        worksheet.Cells[i + 8, j + 1].Value = dataGridView.Rows[i].Cells[j].Value?.ToString();
                    }
                }

                // Tự động điều chỉnh độ rộng của các cột
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Đóng khung cho các dòng dữ liệu
                using (var range = worksheet.Cells[7, 1, dataGridView.Rows.Count + 7, dataGridView.Columns.Count])
                {
                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                }

                // Lưu file Excel
                FileInfo file = new FileInfo(filePath);
                package.SaveAs(file);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = "LichSuThanhToan.xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ExportToExcel(dgLichSuThanhToan, saveFileDialog.FileName);
                MessageBox.Show("Xuất dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtIDtimkiem.Text);
                dgLichSuThanhToan.DataSource = blllichsu.timkiemLichSu(id);
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm đúng định dạng");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dgLichSuThanhToan.DataSource = blllichsu.getLichSu();
            TinhTongDV();
        }

        int hangdoi = -1;
        private void dgLichSuThanhToan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                hangdoi = e.RowIndex;
                idct = dgLichSuThanhToan[1, hangdoi].Value.ToString();
                tenhd = dgLichSuThanhToan[2, hangdoi].Value.ToString();
                tenphong = dgLichSuThanhToan[3, hangdoi].Value.ToString();
                ngaybd = dgLichSuThanhToan[4, hangdoi].Value.ToString();
                ngaykt = dgLichSuThanhToan[5, hangdoi].Value.ToString();
                tiendv = dgLichSuThanhToan[6, hangdoi].Value.ToString();
                tienphong = dgLichSuThanhToan[7, hangdoi].Value.ToString();
                tongtien = dgLichSuThanhToan[8, hangdoi].Value.ToString();
                ghichu = dgLichSuThanhToan[9, hangdoi].Value.ToString();
                tenkh = dgLichSuThanhToan[10, hangdoi].Value.ToString();
                sdt = dgLichSuThanhToan[11, hangdoi].Value.ToString();
                quequan = dgLichSuThanhToan[12, hangdoi].Value.ToString();
                giaP1t = dgLichSuThanhToan[13, hangdoi].Value.ToString();
            }
            catch
            {

            }
        }

        private void btnExportWord_Click(object sender, EventArgs e)
        {
            frmXuathoadon xuat = new frmXuathoadon(this);
            xuat.ShowDialog();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(hangdoi < 0)
            {               
                btnExportWord.Enabled = false;
            }
            else
            {
                btnExportExcel.Enabled = true;
                btnExportWord.Enabled = true;
            }
        }

        private void dtpStart_ValueChanged(object sender, EventArgs e)
        {
            DateTime startDate = dtpStart.Value;
            DateTime endDate = dtpEnd.Value;
            dgLichSuThanhToan.DataSource = blllichsu.getlichsuDatetime(startDate, endDate);
            TinhTongDV();
        }

        private void dtpEnd_ValueChanged(object sender, EventArgs e)
        {
            DateTime startDate = dtpStart.Value;
            DateTime endDate = dtpEnd.Value;
            dgLichSuThanhToan.DataSource = blllichsu.getlichsuDatetime(startDate, endDate);
            TinhTongDV();
        }
    }
}
