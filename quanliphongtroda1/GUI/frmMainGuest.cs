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
    public partial class frmMainGuest : Form
    {
        public frmMainGuest()
        {
            InitializeComponent();
        }
        private Form crFrom;
        public frmDangNhap Frmdn;

        private void btnDanhSachPhong_Click(object sender, EventArgs e)
        {
            showForm(new frmPhong());
        }

        public void showForm(Form f)
        {
            if (crFrom != null) { crFrom.Close(); }
            crFrom = f;
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            panelMain.Controls.Add(f);
            f.BringToFront();
            f.Show();

        }

        private void frmMainGuest_Load(object sender, EventArgs e)
        {
            Form f = new frmDangNhap();
            f.Hide();
        }

        private void btnDanhSachLoaiPhong_Click(object sender, EventArgs e)
        {
            showForm(new frmLoaiPhong());
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnGioithieu_Click(object sender, EventArgs e)
        {
            showForm(new frmGioithieu());   
        }
    }
}
