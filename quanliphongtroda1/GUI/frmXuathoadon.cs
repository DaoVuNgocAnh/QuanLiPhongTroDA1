
using Aspose.Words;//Thêm thư viện này (file Dll\Aspose.Word.dll)
using Aspose.Words.Tables;
using BLL;
using GUI;
using System;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;
using ThuVienWinform.Report.AsposeWordExtension;//thêm thư viện này (File Lib\ReportExtentionMethod.cs)

namespace XuatBaoCaoWordBangMailMergeAspose
{
    public partial class frmXuathoadon : Form
    {
        private frmLichSuThue frmls;
        public frmXuathoadon(frmLichSuThue frmls)
        {
            InitializeComponent();
            this.frmls = frmls;
        }
        BLL_LichSuThanhToan bllls = new BLL_LichSuThanhToan();
        
        
        private void frmXuathoadon_Load(object sender, EventArgs e)
        {
            txtidct.Text = frmls.idct;
            txthopdong.Text = frmls.tenhd;
            txtTenPhong.Text = frmls.tenphong;
            txtNgayThue.Text = DateTime.Parse( frmls.ngaybd).ToString("dd-MM-yyyy");
            txtNgayKetThuc.Text = DateTime.Parse(frmls.ngaykt).ToString("dd-MM-yyyy");
            txtTienDV.Text = frmls.tiendv;
            txtTThue.Text = ((DateTime.Parse(frmls.ngaykt).Year - DateTime.Parse(frmls.ngaybd).Year) * 12 + DateTime.Parse(frmls.ngaykt).Month - DateTime.Parse(frmls.ngaybd).Month).ToString();
            txtTienPhong.Text = frmls.tienphong;
            txtTongTien.Text = frmls.tongtien;
            txtGhiChu.Text = frmls.ghichu;
            txtTENKH.Text = frmls.tenkh;
            txtSDT.Text = frmls.sdt;
            txtQueQuan.Text = frmls.quequan;
            txtTP1T.Text = frmls.giaP1t;
        }

        private void btnXuat_Click_1(object sender, EventArgs e)
        {
            var homNay = DateTime.Now;
            //Bước 1: Nạp file mẫu
            Document baoCao = new Document("D:\\bài tập c#\\quanliphongtroda1\\GUI\\Resources\\Mau_Bao_Cao.doc");

            //Bước 2: Điền các thông tin cố định
            baoCao.MailMerge.Execute(new[] { "Ngay_Thang_Nam_BC" }, new[] { string.Format("           Ngày {0} tháng {1} năm {2}", homNay.Day, homNay.Month, homNay.Year) });
            baoCao.MailMerge.Execute(new[] { "IDCT" }, new[] { txtidct.Text });
            baoCao.MailMerge.Execute(new[] { "TENHD" }, new[] { txthopdong.Text });
            baoCao.MailMerge.Execute(new[] { "HO_TEN" }, new[] { txtTENKH.Text });
            baoCao.MailMerge.Execute(new[] { "SDT" }, new[] { txtSDT.Text });
            baoCao.MailMerge.Execute(new[] { "Que_Quan" }, new[] { txtQueQuan.Text });
            baoCao.MailMerge.Execute(new[] { "TENPHONG" }, new[] { txtTienPhong.Text });
            baoCao.MailMerge.Execute(new[] { "TP1T" }, new[] { txtTP1T.Text });
            baoCao.MailMerge.Execute(new[] { "NGAY_THUE" }, new[] { txtNgayThue.Text });
            baoCao.MailMerge.Execute(new[] { "SOTHANG" }, new[] { txtTThue.Text });
            baoCao.MailMerge.Execute(new[] { "NGAY_KT" }, new[] { txtNgayKetThuc.Text });
            baoCao.MailMerge.Execute(new[] { "TTP" }, new[] { txtTienPhong.Text });
            baoCao.MailMerge.Execute(new[] { "TDV" }, new[] { txtTienDV.Text });
            baoCao.MailMerge.Execute(new[] { "TT" }, new[] { txtTongTien.Text });
            baoCao.MailMerge.Execute(new[] { "ghichu" }, new[] { txtGhiChu.Text });

            

            //Bước 4: Lưu và mở file
            baoCao.SaveAndOpenFile("BaoCao.doc");
        }
    }
}

