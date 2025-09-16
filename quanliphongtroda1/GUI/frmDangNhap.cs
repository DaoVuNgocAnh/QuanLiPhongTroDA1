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

namespace GUI
{
    public partial class frmDangNhap : Form
    {
        private TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaikhoan.Text;
            string matKhau = txtMatkhau.Text;
            DataTable dataTable = taiKhoanBLL.DangNhap(taiKhoan, matKhau);
            int A = dataTable.Rows.Count;
            if (A > 0)
            {
                string quyen = dataTable.Rows[0]["TenQuyen"].ToString();
                MessageBox.Show("Đăng nhập thành công!");

                if (quyen == "ADMIN")
                {
                    frmMain main = new frmMain();
                    main.Show();
                }
                else if (quyen == "USER")
                {
                    frmMainGuest guest = new frmMainGuest();
                    guest.Show();
                }

                this.Hide(); // Ẩn form đăng nhập sau khi mở form mới
            }
            else
            {
                MessageBox.Show("Đăng nhập thất bại. Vui lòng kiểm tra lại tài khoản và mật khẩu.");
            }

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaikhoan.Text;
            string matKhau = txtMatkhau.Text;
            string matKhauMoi = Prompt.ShowDialog("Nhập mật khẩu mới:", "Đổi Mật Khẩu");

            DataTable dataTable = taiKhoanBLL.DangNhap(taiKhoan, matKhau);
            if (dataTable.Rows.Count > 0)
            {
                if (taiKhoanBLL.DoiMatKhau(taiKhoan, matKhau, matKhauMoi))
                {
                    MessageBox.Show("Đổi mật khẩu thành công!");
                }
                else
                {
                    MessageBox.Show("Đổi mật khẩu thất bại.");
                }
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không đúng.");
            }
        }

        public static class Prompt
        {
            public static string ShowDialog(string text, string caption)
            {
                Form prompt = new Form()
                {
                    Width = 400,
                    Height = 150,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    Text = caption,
                    StartPosition = FormStartPosition.CenterScreen
                };
                Label textLabel = new Label() { Left = 50, Top = 20, Text = text };
                TextBox textBox = new TextBox() { Left = 50, Top = 50, Width = 300 };
                Button confirmation = new Button() { Text = "OK", Left = 250, Width = 100, Top = 70 };
                confirmation.Click += (sender, e) => { prompt.Close(); };
                prompt.Controls.Add(textBox);
                prompt.Controls.Add(confirmation);
                prompt.Controls.Add(textLabel);
                prompt.AcceptButton = confirmation;

                prompt.ShowDialog();
                return textBox.Text;
            }
        }
    }
}
