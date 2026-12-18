using QLChoThueThietBi.Class;
using QLChoThueThietBi.FrmBaocao;
using QLChoThueThietBi.FrmDangNhap;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Windows.SqlClient;


namespace QLChoThueThietBi
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            Class.Functions.Connect();
            Phanquyenmenu();
            Hienthithongtindangnhap();
        }
        private void Hienthithongtindangnhap()
        {
            if (Phiendangnhap.DaDangNhap() == true)
            {
                pnlThongtin.Visible = true;
                lblTendangnhap.Text = "Nhân viên: " + Phiendangnhap.TenNV;
                lblVaitro.Text = "Vai trò: " + Phiendangnhap.VaiTro;
            }
            else
            {
                pnlThongtin.Visible = false;
                lblTendangnhap.Text = "";
                lblVaitro.Text = "";
            }
        }
        private void Phanquyenmenu()
        {
            if(Phiendangnhap.DaDangNhap()==false)
            {
                mnuDanhmuc.Enabled = false;
                mnuDichvu.Enabled = false;
                mnuBaocao.Enabled = false;
                mnuQuanlytaikhoan.Enabled = false;
                mnuDangxuat.Enabled = false;
                mnuDangnhap.Enabled = true;
                MessageBox.Show("Hệ thống quản lý cho thuê thiết bị - Chưa đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            mnuDangnhap.Enabled = false;
            mnuDangxuat.Enabled = true;

        if(Phanquyen.Admin()==true)
            {
                mnuDanhmuc.Enabled = true;
                mnuDichvu.Enabled = true;
                mnuBaocao.Enabled = true;
                mnuQuanlytaikhoan.Enabled = true;
            }
            else if (Phanquyen.Nhanvienkho() == true)
            {
                mnuDanhmuc.Enabled = true;
                mnuDichvu.Enabled = true;
                mnuBaocao.Enabled = false;
                mnuQuanlytaikhoan.Enabled = false;
            }
            else if (Phanquyen.Nhanvienchothue() == true)
            {
                mnuDanhmuc.Enabled = true;
                mnuDichvu.Enabled = true;
                mnuBaocao.Enabled = false;
                mnuQuanlytaikhoan.Enabled = false;
            }
            else if (Phanquyen.Ketoan() == true)
            {
                mnuDanhmuc.Enabled = false;
                mnuDichvu.Enabled = false;
                mnuBaocao.Enabled = true;
                mnuQuanlytaikhoan.Enabled = false;
            }
            else
            {
                mnuDanhmuc.Enabled = false;
                mnuDichvu.Enabled = false;
                mnuBaocao.Enabled = false;
                mnuQuanlytaikhoan.Enabled = false;
            }


        }
        
        private void CenterMenu()
        {
            if (mnuTrangchu == null)
                return;
            mnuTrangchu.AutoSize = false;
            mnuTrangchu.Height = 40;
            mnuTrangchu.Padding = new Padding(0);
            mnuTrangchu.Margin = new Padding(0);

            var dsMuc = mnuTrangchu.Items.OfType<ToolStripMenuItem>()
                                        .Where(m => m.Visible)
                                        .ToList();
            if (dsMuc.Count == 0)
                return;
            int tongrong = mnuTrangchu.ClientSize.Width;
            int rongmoi = tongrong / dsMuc.Count;
            int phandu = tongrong % dsMuc.Count;

            mnuTrangchu.SuspendLayout();
            for (int i = 0; i < dsMuc.Count; i++)
            {
                var muc = dsMuc[i];
                muc.AutoSize = false;
                int rongact = rongmoi + (i == dsMuc.Count - 1 ? phandu : 0);
                muc.Size = new Size(rongact, mnuTrangchu.Height);
                muc.TextAlign = ContentAlignment.MiddleCenter;

            }
            mnuTrangchu.ResumeLayout(true);



        }

        private void FrmMain_Shown(object sender, EventArgs e)
        {
            CenterMenu();
        }

        private void FrmMain_Resize(object sender, EventArgs e)
        {
            CenterMenu();
        }

        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void thiếtBịBánChạyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmBaocao.Frmtop5thietbithuenhieunhat a = new FrmBaocao.Frmtop5thietbithuenhieunhat();
            a.Show();

        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Class.Functions.Disconnect();
            Application.Exit();

        }

        private void mnuDoanhthu_Click(object sender, EventArgs e)
        {
            FrmBaocao.FrmBaocaodoanhthu a = new FrmBaocao.FrmBaocaodoanhthu();
            a.Show();
        }

        private void mnuThietbithuetrehan_Click(object sender, EventArgs e)
        {
            FrmBaocao.FrmBaocaothuechuatra a = new FrmBaocao.FrmBaocaothuechuatra();
            a.Show();
        }

        private void mnuHopdongtheotrangthai_Click(object sender, EventArgs e)
        {
            FrmBaocao.FrmBaocaothuedatra a = new FrmBaocao.FrmBaocaothuedatra();
            a.Show();
        }

        private void mnuThietbi_Click(object sender, EventArgs e)
        {
            FrmQuanLyThietBi a = new FrmQuanLyThietBi();
            a.Show();
        }

        private void mnuKhachhang_Click(object sender, EventArgs e)
        {
            FrmQuanLyKhachHang.FrmQuanLyKhachHang a = new FrmQuanLyKhachHang.FrmQuanLyKhachHang();
            a.Show();
        }

        private void mnuChothuethietbi_Click(object sender, EventArgs e)
        {
            FrmLapDonDatThue.FrmLapDonDatThue a = new FrmLapDonDatThue.FrmLapDonDatThue();
            a.Show();

        }

        private void mnuBangiaothietbi_Click(object sender, EventArgs e)
        {
            FrmBanGiaoThietBi.FrmBanGiaoThietBi a = new FrmBanGiaoThietBi.FrmBanGiaoThietBi();
            a.Show();
        }

        private void mnuGiahanthue_Click(object sender, EventArgs e)
        {
            QLChoThueThietBi.FrmGiahan.BaocaoGiahanngaythue a = new QLChoThueThietBi.FrmGiahan.BaocaoGiahanngaythue();
            a.Show();
        }

        private void mnuNhantrathietbi_Click(object sender, EventArgs e)
        {
            FrmNhantrathietbi.FrmNhantrathietbi a = new FrmNhantrathietbi.FrmNhantrathietbi();
            a.Show();

        }

        private void mnuThanhtoan_Click(object sender, EventArgs e)
        {
            FrmThanhtoan.FrmThanhtoan a = new FrmThanhtoan.FrmThanhtoan();
            a.Show();
        }

        private void mnuDangnhap_Click(object sender, EventArgs e)
        {
           
            FrmDangNhap.FrmDangNhap a = new FrmDangNhap.FrmDangNhap();
            a.Show();
            Phanquyenmenu();
            Hienthithongtindangnhap();
            CenterMenu();
        }

        private void mnuQuanlytaikhoan_Click(object sender, EventArgs e)
        {
            if (Phanquyen.YeucauAdmin() == false)
                return;
            FrmQuanlytaikhoan.FrmQuanlytaikhoan a = new FrmQuanlytaikhoan.FrmQuanlytaikhoan();
            a.Show();
        }

        private void mnuDangxuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Phiendangnhap.DangXuat();
                Phanquyenmenu();
                Hienthithongtindangnhap();
                this.Close();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }

} 
