using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmGioithieu : Form
    {
        public frmGioithieu()
        {
            InitializeComponent();
        }

        private void frmGioithieu_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // URL muốn mở
            string url = "https://www.facebook.com/ngocanh.dao.31521?locale=vi_VN";

            // Mở URL trong trình duyệt mặc định
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở URL. Lỗi: {ex.Message}");
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // URL muốn mở
            string url = "https://www.instagram.com/_dnah.179/";

            // Mở URL trong trình duyệt mặc định
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể mở URL. Lỗi: {ex.Message}");
            }
        }
    }
}
