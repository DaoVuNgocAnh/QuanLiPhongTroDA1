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
using System.Security.Cryptography;
using System.Web.UI.WebControls;

namespace GUI
{
    public partial class frmMain : Form
    {
        private Form crFrom;
        public frmDangNhap Frmdn;
        public frmMain()
        {
            InitializeComponent();
           
        }

        private void frmLoaiPhong_ExitButtonClicked(object sender, EventArgs e)
        {
            // Xóa các panel trên form này
            panelMain.Controls.Clear();
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            
            
            Form f = new frmDangNhap();
            f.Hide();
        }


        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public void showForm(Form f)
        {
            if (crFrom != null) {  crFrom.Close(); }
            crFrom = f;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            panelMain.Controls.Add(f);
            f.BringToFront();
            f.Show();

        }

        private void btnDanhSachPhong_Click(object sender, EventArgs e)
        {

            showForm(new frmPhong());
        }

        private void btnDanhSachKhachHang_Click(object sender, EventArgs e)
        {
            showForm(new frmKhachHang());
        }

        private void btnDanhSachDichVu_Click(object sender, EventArgs e)
        {
            showForm(new frmDichVu());
        }

        private void btnDanhSachLoaiPhong_Click(object sender, EventArgs e)
        {
            showForm(new frmLoaiPhong());
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát khỏi chương trình không?", "thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Frmdn != null)
            {
                Frmdn.Show();
            }
           
        }

        private void btnHopĐongThue_Click(object sender, EventArgs e)
        {
            showForm(new frmHopDongThue());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Xóa các điều khiển trên Panel trừ PictureBox
            for (int i = panelMain.Controls.Count - 1; i >= 0; i--)
            {
                Control control = panelMain.Controls[i];
                if (control != Pic1)
                {
                    panelMain.Controls.Remove(control);
                }
            }
        }

        private void btnCtHoaDon_Click(object sender, EventArgs e)
        {
            showForm(new frmChiTietHD());
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            showForm(new frmThanhToan());
        }

        private void RealTime_Tick(object sender, EventArgs e)
        {
            lbRealTime.Text = DateTime.Now.ToString("dd/MM/yyyy \n HH:mm:ss");
        }

        private void btnLichSuThanhToan_Click(object sender, EventArgs e)
        {
            showForm(new frmLichSuThue());
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnGioiThieu_Click(object sender, EventArgs e)
        {
            showForm(new frmGioithieu());
        }
    }
}
