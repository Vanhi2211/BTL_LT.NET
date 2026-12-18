namespace QLChoThueThietBi
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.mnuTrangchu = new System.Windows.Forms.MenuStrip();
            this.mnuTrangchuchinh = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhmuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThietbi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKhachhang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDichvu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChothuethietbi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBangiaothietbi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGiahanthue = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhantrathietbi = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThanhtoan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaocao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoanhthu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThietbithuetrehan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThietbithuenhieunhat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHopdongtheotrangthai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaikhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangnhap = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDangxuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanlytaikhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlThongtin = new System.Windows.Forms.Panel();
            this.lblTendangnhap = new System.Windows.Forms.Label();
            this.lblVaitro = new System.Windows.Forms.Label();
            this.mnuTrangchu.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlThongtin.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnuTrangchu
            // 
            this.mnuTrangchu.BackColor = System.Drawing.Color.LightSteelBlue;
            this.mnuTrangchu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuTrangchu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnuTrangchu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTrangchuchinh,
            this.mnuDanhmuc,
            this.mnuDichvu,
            this.mnuBaocao,
            this.mnuTaikhoan,
            this.mnuThoat});
            this.mnuTrangchu.Location = new System.Drawing.Point(0, 0);
            this.mnuTrangchu.Name = "mnuTrangchu";
            this.mnuTrangchu.Padding = new System.Windows.Forms.Padding(16, 6, 16, 6);
            this.mnuTrangchu.Size = new System.Drawing.Size(916, 39);
            this.mnuTrangchu.TabIndex = 0;
            this.mnuTrangchu.Text = "menuTrangchu";
            // 
            // mnuTrangchuchinh
            // 
            this.mnuTrangchuchinh.Name = "mnuTrangchuchinh";
            this.mnuTrangchuchinh.Size = new System.Drawing.Size(100, 27);
            this.mnuTrangchuchinh.Text = "Trang chủ";
            // 
            // mnuDanhmuc
            // 
            this.mnuDanhmuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuThietbi,
            this.mnuKhachhang});
            this.mnuDanhmuc.Name = "mnuDanhmuc";
            this.mnuDanhmuc.Size = new System.Drawing.Size(103, 27);
            this.mnuDanhmuc.Text = "Danh mục";
            // 
            // mnuThietbi
            // 
            this.mnuThietbi.Name = "mnuThietbi";
            this.mnuThietbi.Size = new System.Drawing.Size(185, 28);
            this.mnuThietbi.Text = "Thiết bị";
            this.mnuThietbi.Click += new System.EventHandler(this.mnuThietbi_Click);
            // 
            // mnuKhachhang
            // 
            this.mnuKhachhang.Name = "mnuKhachhang";
            this.mnuKhachhang.Size = new System.Drawing.Size(185, 28);
            this.mnuKhachhang.Text = "Khách hàng";
            this.mnuKhachhang.Click += new System.EventHandler(this.mnuKhachhang_Click);
            // 
            // mnuDichvu
            // 
            this.mnuDichvu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuChothuethietbi,
            this.mnuBangiaothietbi,
            this.mnuGiahanthue,
            this.mnuNhantrathietbi,
            this.mnuThanhtoan});
            this.mnuDichvu.Name = "mnuDichvu";
            this.mnuDichvu.Size = new System.Drawing.Size(81, 27);
            this.mnuDichvu.Text = "Dịch vụ";
            // 
            // mnuChothuethietbi
            // 
            this.mnuChothuethietbi.Name = "mnuChothuethietbi";
            this.mnuChothuethietbi.Size = new System.Drawing.Size(224, 28);
            this.mnuChothuethietbi.Text = "Cho thuê thiết bị";
            this.mnuChothuethietbi.Click += new System.EventHandler(this.mnuChothuethietbi_Click);
            // 
            // mnuBangiaothietbi
            // 
            this.mnuBangiaothietbi.Name = "mnuBangiaothietbi";
            this.mnuBangiaothietbi.Size = new System.Drawing.Size(224, 28);
            this.mnuBangiaothietbi.Text = "Bàn giao thiết bị";
            this.mnuBangiaothietbi.Click += new System.EventHandler(this.mnuBangiaothietbi_Click);
            // 
            // mnuGiahanthue
            // 
            this.mnuGiahanthue.Name = "mnuGiahanthue";
            this.mnuGiahanthue.Size = new System.Drawing.Size(224, 28);
            this.mnuGiahanthue.Text = "Gia hạn thuê";
            this.mnuGiahanthue.Click += new System.EventHandler(this.mnuGiahanthue_Click);
            // 
            // mnuNhantrathietbi
            // 
            this.mnuNhantrathietbi.Name = "mnuNhantrathietbi";
            this.mnuNhantrathietbi.Size = new System.Drawing.Size(224, 28);
            this.mnuNhantrathietbi.Text = "Nhận trả thiết bị";
            this.mnuNhantrathietbi.Click += new System.EventHandler(this.mnuNhantrathietbi_Click);
            // 
            // mnuThanhtoan
            // 
            this.mnuThanhtoan.Name = "mnuThanhtoan";
            this.mnuThanhtoan.Size = new System.Drawing.Size(224, 28);
            this.mnuThanhtoan.Text = "Thanh toán";
            this.mnuThanhtoan.Click += new System.EventHandler(this.mnuThanhtoan_Click);
            // 
            // mnuBaocao
            // 
            this.mnuBaocao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDoanhthu,
            this.mnuThietbithuetrehan,
            this.mnuThietbithuenhieunhat,
            this.mnuHopdongtheotrangthai});
            this.mnuBaocao.Name = "mnuBaocao";
            this.mnuBaocao.Size = new System.Drawing.Size(85, 27);
            this.mnuBaocao.Text = "Báo cáo";
            // 
            // mnuDoanhthu
            // 
            this.mnuDoanhthu.Name = "mnuDoanhthu";
            this.mnuDoanhthu.Size = new System.Drawing.Size(291, 28);
            this.mnuDoanhthu.Text = "Doanh thu";
            this.mnuDoanhthu.Click += new System.EventHandler(this.mnuDoanhthu_Click);
            // 
            // mnuThietbithuetrehan
            // 
            this.mnuThietbithuetrehan.Name = "mnuThietbithuetrehan";
            this.mnuThietbithuetrehan.Size = new System.Drawing.Size(291, 28);
            this.mnuThietbithuetrehan.Text = "Thiết bị thuê trễ hạn";
            this.mnuThietbithuetrehan.Click += new System.EventHandler(this.mnuThietbithuetrehan_Click);
            // 
            // mnuThietbithuenhieunhat
            // 
            this.mnuThietbithuenhieunhat.Name = "mnuThietbithuenhieunhat";
            this.mnuThietbithuenhieunhat.Size = new System.Drawing.Size(291, 28);
            this.mnuThietbithuenhieunhat.Text = "Thiết bị thuê nhiều nhất";
            this.mnuThietbithuenhieunhat.Click += new System.EventHandler(this.thiếtBịBánChạyToolStripMenuItem_Click);
            // 
            // mnuHopdongtheotrangthai
            // 
            this.mnuHopdongtheotrangthai.Name = "mnuHopdongtheotrangthai";
            this.mnuHopdongtheotrangthai.Size = new System.Drawing.Size(291, 28);
            this.mnuHopdongtheotrangthai.Text = "Hợp đồng theo trạng thái";
            this.mnuHopdongtheotrangthai.Click += new System.EventHandler(this.mnuHopdongtheotrangthai_Click);
            // 
            // mnuTaikhoan
            // 
            this.mnuTaikhoan.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDangnhap,
            this.mnuDangxuat,
            this.mnuQuanlytaikhoan});
            this.mnuTaikhoan.Name = "mnuTaikhoan";
            this.mnuTaikhoan.Size = new System.Drawing.Size(96, 27);
            this.mnuTaikhoan.Text = "Tài khoản";
            this.mnuTaikhoan.Click += new System.EventHandler(this.tàiKhoảnToolStripMenuItem_Click);
            // 
            // mnuDangnhap
            // 
            this.mnuDangnhap.Name = "mnuDangnhap";
            this.mnuDangnhap.Size = new System.Drawing.Size(229, 28);
            this.mnuDangnhap.Text = "Đăng nhập";
            this.mnuDangnhap.Click += new System.EventHandler(this.mnuDangnhap_Click);
            // 
            // mnuDangxuat
            // 
            this.mnuDangxuat.Name = "mnuDangxuat";
            this.mnuDangxuat.Size = new System.Drawing.Size(229, 28);
            this.mnuDangxuat.Text = "Đăng xuất";
            this.mnuDangxuat.Click += new System.EventHandler(this.mnuDangxuat_Click);
            // 
            // mnuQuanlytaikhoan
            // 
            this.mnuQuanlytaikhoan.Name = "mnuQuanlytaikhoan";
            this.mnuQuanlytaikhoan.Size = new System.Drawing.Size(229, 28);
            this.mnuQuanlytaikhoan.Text = "Quản lý tài khoản";
            this.mnuQuanlytaikhoan.Click += new System.EventHandler(this.mnuQuanlytaikhoan_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(68, 27);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.pnlThongtin);
            this.panel1.Location = new System.Drawing.Point(0, 42);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(916, 426);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pnlThongtin
            // 
            this.pnlThongtin.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.pnlThongtin.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlThongtin.Controls.Add(this.lblVaitro);
            this.pnlThongtin.Controls.Add(this.lblTendangnhap);
            this.pnlThongtin.Location = new System.Drawing.Point(284, 76);
            this.pnlThongtin.Name = "pnlThongtin";
            this.pnlThongtin.Size = new System.Drawing.Size(367, 101);
            this.pnlThongtin.TabIndex = 0;
            this.pnlThongtin.Visible = false;
            // 
            // lblTendangnhap
            // 
            this.lblTendangnhap.AutoSize = true;
            this.lblTendangnhap.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTendangnhap.Location = new System.Drawing.Point(38, 20);
            this.lblTendangnhap.Name = "lblTendangnhap";
            this.lblTendangnhap.Size = new System.Drawing.Size(124, 23);
            this.lblTendangnhap.TabIndex = 0;
            this.lblTendangnhap.Text = "Tên đăng nhập";
            // 
            // lblVaitro
            // 
            this.lblVaitro.AutoSize = true;
            this.lblVaitro.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVaitro.Location = new System.Drawing.Point(38, 56);
            this.lblVaitro.Name = "lblVaitro";
            this.lblVaitro.Size = new System.Drawing.Size(60, 23);
            this.lblVaitro.TabIndex = 1;
            this.lblVaitro.Text = "Vai trò";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(916, 468);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.mnuTrangchu);
            this.MainMenuStrip = this.mnuTrangchu;
            this.Name = "FrmMain";
            this.Text = "Hệ thống quản lý cho thuê thiết bị";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.Shown += new System.EventHandler(this.FrmMain_Shown);
            this.Resize += new System.EventHandler(this.FrmMain_Resize);
            this.mnuTrangchu.ResumeLayout(false);
            this.mnuTrangchu.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.pnlThongtin.ResumeLayout(false);
            this.pnlThongtin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mnuTrangchu;
        private System.Windows.Forms.ToolStripMenuItem mnuTrangchuchinh;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhmuc;
        private System.Windows.Forms.ToolStripMenuItem mnuThietbi;
        private System.Windows.Forms.ToolStripMenuItem mnuKhachhang;
        private System.Windows.Forms.ToolStripMenuItem mnuDichvu;
        private System.Windows.Forms.ToolStripMenuItem mnuChothuethietbi;
        private System.Windows.Forms.ToolStripMenuItem mnuBangiaothietbi;
        private System.Windows.Forms.ToolStripMenuItem mnuGiahanthue;
        private System.Windows.Forms.ToolStripMenuItem mnuNhantrathietbi;
        private System.Windows.Forms.ToolStripMenuItem mnuThanhtoan;
        private System.Windows.Forms.ToolStripMenuItem mnuBaocao;
        private System.Windows.Forms.ToolStripMenuItem mnuTaikhoan;
        private System.Windows.Forms.ToolStripMenuItem mnuDangnhap;
        private System.Windows.Forms.ToolStripMenuItem mnuDangxuat;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanlytaikhoan;
        private System.Windows.Forms.ToolStripMenuItem mnuDoanhthu;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuThietbithuetrehan;
        private System.Windows.Forms.ToolStripMenuItem mnuThietbithuenhieunhat;
        private System.Windows.Forms.ToolStripMenuItem mnuHopdongtheotrangthai;
        private System.Windows.Forms.Panel pnlThongtin;
        private System.Windows.Forms.Label lblVaitro;
        private System.Windows.Forms.Label lblTendangnhap;
    }
}

