namespace QLChoThueThietBi.FrmBanGiaoThietBi
{
    partial class FrmBanGiaoThietBi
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
            this.label1 = new System.Windows.Forms.Label();
            this.grpThongTinDon = new System.Windows.Forms.GroupBox();
            this.txtNhanVien = new System.Windows.Forms.TextBox();
            this.txtKhachThue = new System.Windows.Forms.TextBox();
            this.dtpNgayBanGiao = new System.Windows.Forms.DateTimePicker();
            this.cboMaDon = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.lblNgayBanGiao = new System.Windows.Forms.Label();
            this.lblKhachThue = new System.Windows.Forms.Label();
            this.lblMaDon = new System.Windows.Forms.Label();
            this.grpChiTiet = new System.Windows.Forms.GroupBox();
            this.dgridChiTietBanGiao = new System.Windows.Forms.DataGridView();
            this.grpGhiChu = new System.Windows.Forms.GroupBox();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnKiemTra = new System.Windows.Forms.Button();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblNgayThue = new System.Windows.Forms.Label();
            this.txtTungay = new System.Windows.Forms.TextBox();
            this.txtDenNgay = new System.Windows.Forms.TextBox();
            this.btnDong = new System.Windows.Forms.Button();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDen = new System.Windows.Forms.Label();
            this.grpThongTinDon.SuspendLayout();
            this.grpChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgridChiTietBanGiao)).BeginInit();
            this.grpGhiChu.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(387, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(320, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "BÀN GIAO THIẾT BỊ";
            // 
            // grpThongTinDon
            // 
            this.grpThongTinDon.Controls.Add(this.lblDen);
            this.grpThongTinDon.Controls.Add(this.txtDenNgay);
            this.grpThongTinDon.Controls.Add(this.txtTungay);
            this.grpThongTinDon.Controls.Add(this.lblNgayThue);
            this.grpThongTinDon.Controls.Add(this.txtNhanVien);
            this.grpThongTinDon.Controls.Add(this.txtKhachThue);
            this.grpThongTinDon.Controls.Add(this.dtpNgayBanGiao);
            this.grpThongTinDon.Controls.Add(this.cboMaDon);
            this.grpThongTinDon.Controls.Add(this.lblNhanVien);
            this.grpThongTinDon.Controls.Add(this.lblNgayBanGiao);
            this.grpThongTinDon.Controls.Add(this.lblKhachThue);
            this.grpThongTinDon.Controls.Add(this.lblMaDon);
            this.grpThongTinDon.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongTinDon.Location = new System.Drawing.Point(34, 93);
            this.grpThongTinDon.Name = "grpThongTinDon";
            this.grpThongTinDon.Size = new System.Drawing.Size(999, 193);
            this.grpThongTinDon.TabIndex = 1;
            this.grpThongTinDon.TabStop = false;
            this.grpThongTinDon.Text = "Thông tin đơn đặt thuê";
            // 
            // txtNhanVien
            // 
            this.txtNhanVien.Location = new System.Drawing.Point(682, 102);
            this.txtNhanVien.Name = "txtNhanVien";
            this.txtNhanVien.ReadOnly = true;
            this.txtNhanVien.Size = new System.Drawing.Size(231, 30);
            this.txtNhanVien.TabIndex = 7;
            // 
            // txtKhachThue
            // 
            this.txtKhachThue.Location = new System.Drawing.Point(152, 98);
            this.txtKhachThue.Name = "txtKhachThue";
            this.txtKhachThue.ReadOnly = true;
            this.txtKhachThue.Size = new System.Drawing.Size(186, 30);
            this.txtKhachThue.TabIndex = 6;
            // 
            // dtpNgayBanGiao
            // 
            this.dtpNgayBanGiao.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpNgayBanGiao.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayBanGiao.Location = new System.Drawing.Point(682, 41);
            this.dtpNgayBanGiao.Name = "dtpNgayBanGiao";
            this.dtpNgayBanGiao.Size = new System.Drawing.Size(231, 30);
            this.dtpNgayBanGiao.TabIndex = 5;
            // 
            // cboMaDon
            // 
            this.cboMaDon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMaDon.FormattingEnabled = true;
            this.cboMaDon.Location = new System.Drawing.Point(152, 45);
            this.cboMaDon.Name = "cboMaDon";
            this.cboMaDon.Size = new System.Drawing.Size(186, 31);
            this.cboMaDon.TabIndex = 4;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhanVien.Location = new System.Drawing.Point(474, 102);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(162, 22);
            this.lblNhanVien.TabIndex = 3;
            this.lblNhanVien.Text = "Nhân viên bàn giao";
            // 
            // lblNgayBanGiao
            // 
            this.lblNgayBanGiao.AutoSize = true;
            this.lblNgayBanGiao.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayBanGiao.Location = new System.Drawing.Point(474, 49);
            this.lblNgayBanGiao.Name = "lblNgayBanGiao";
            this.lblNgayBanGiao.Size = new System.Drawing.Size(123, 22);
            this.lblNgayBanGiao.TabIndex = 2;
            this.lblNgayBanGiao.Text = "Ngày bàn giao";
            this.lblNgayBanGiao.Click += new System.EventHandler(this.label4_Click);
            // 
            // lblKhachThue
            // 
            this.lblKhachThue.AutoSize = true;
            this.lblKhachThue.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKhachThue.Location = new System.Drawing.Point(36, 98);
            this.lblKhachThue.Name = "lblKhachThue";
            this.lblKhachThue.Size = new System.Drawing.Size(101, 22);
            this.lblKhachThue.TabIndex = 1;
            this.lblKhachThue.Text = "Khách hàng";
            // 
            // lblMaDon
            // 
            this.lblMaDon.AutoSize = true;
            this.lblMaDon.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaDon.Location = new System.Drawing.Point(36, 49);
            this.lblMaDon.Name = "lblMaDon";
            this.lblMaDon.Size = new System.Drawing.Size(71, 22);
            this.lblMaDon.TabIndex = 0;
            this.lblMaDon.Text = "Mã đơn";
            // 
            // grpChiTiet
            // 
            this.grpChiTiet.Controls.Add(this.dgridChiTietBanGiao);
            this.grpChiTiet.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpChiTiet.Location = new System.Drawing.Point(34, 292);
            this.grpChiTiet.Name = "grpChiTiet";
            this.grpChiTiet.Size = new System.Drawing.Size(999, 144);
            this.grpChiTiet.TabIndex = 2;
            this.grpChiTiet.TabStop = false;
            this.grpChiTiet.Text = "Chi tiết thiết bị bàn giao";
            // 
            // dgridChiTietBanGiao
            // 
            this.dgridChiTietBanGiao.AllowUserToAddRows = false;
            this.dgridChiTietBanGiao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgridChiTietBanGiao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgridChiTietBanGiao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTinhTrang});
            this.dgridChiTietBanGiao.Location = new System.Drawing.Point(6, 39);
            this.dgridChiTietBanGiao.MultiSelect = false;
            this.dgridChiTietBanGiao.Name = "dgridChiTietBanGiao";
            this.dgridChiTietBanGiao.ReadOnly = true;
            this.dgridChiTietBanGiao.RowHeadersWidth = 62;
            this.dgridChiTietBanGiao.RowTemplate.Height = 28;
            this.dgridChiTietBanGiao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgridChiTietBanGiao.Size = new System.Drawing.Size(987, 99);
            this.dgridChiTietBanGiao.TabIndex = 0;
            // 
            // grpGhiChu
            // 
            this.grpGhiChu.Controls.Add(this.txtGhiChu);
            this.grpGhiChu.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpGhiChu.Location = new System.Drawing.Point(40, 442);
            this.grpGhiChu.Name = "grpGhiChu";
            this.grpGhiChu.Size = new System.Drawing.Size(987, 100);
            this.grpGhiChu.TabIndex = 3;
            this.grpGhiChu.TabStop = false;
            this.grpGhiChu.Text = "Ghi Chú";
            // 
            // txtGhiChu
            // 
            this.txtGhiChu.Location = new System.Drawing.Point(20, 42);
            this.txtGhiChu.Multiline = true;
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(929, 26);
            this.txtGhiChu.TabIndex = 0;
            // 
            // btnKiemTra
            // 
            this.btnKiemTra.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnKiemTra.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKiemTra.Location = new System.Drawing.Point(279, 548);
            this.btnKiemTra.Name = "btnKiemTra";
            this.btnKiemTra.Size = new System.Drawing.Size(108, 44);
            this.btnKiemTra.TabIndex = 4;
            this.btnKiemTra.Text = "Kiểm tra";
            this.btnKiemTra.UseVisualStyleBackColor = false;
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnXacNhan.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXacNhan.Location = new System.Drawing.Point(456, 548);
            this.btnXacNhan.Name = "btnXacNhan";
            this.btnXacNhan.Size = new System.Drawing.Size(102, 44);
            this.btnXacNhan.TabIndex = 5;
            this.btnXacNhan.Text = "Xác Nhận";
            this.btnXacNhan.UseVisualStyleBackColor = false;
            // 
            // btnHuy
            // 
            this.btnHuy.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnHuy.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Location = new System.Drawing.Point(632, 548);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(75, 44);
            this.btnHuy.TabIndex = 6;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            // 
            // lblNgayThue
            // 
            this.lblNgayThue.AutoSize = true;
            this.lblNgayThue.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayThue.Location = new System.Drawing.Point(36, 157);
            this.lblNgayThue.Name = "lblNgayThue";
            this.lblNgayThue.Size = new System.Drawing.Size(88, 22);
            this.lblNgayThue.TabIndex = 8;
            this.lblNgayThue.Text = "Ngày thuê";
            // 
            // txtTungay
            // 
            this.txtTungay.Location = new System.Drawing.Point(152, 149);
            this.txtTungay.Name = "txtTungay";
            this.txtTungay.Size = new System.Drawing.Size(61, 30);
            this.txtTungay.TabIndex = 9;
            // 
            // txtDenNgay
            // 
            this.txtDenNgay.Location = new System.Drawing.Point(268, 149);
            this.txtDenNgay.Name = "txtDenNgay";
            this.txtDenNgay.Size = new System.Drawing.Size(70, 30);
            this.txtDenNgay.TabIndex = 10;
            // 
            // btnDong
            // 
            this.btnDong.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDong.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDong.Location = new System.Drawing.Point(768, 548);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(75, 44);
            this.btnDong.TabIndex = 7;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            // 
            // colTinhTrang
            // 
            this.colTinhTrang.HeaderText = "Tình trạng";
            this.colTinhTrang.MinimumWidth = 8;
            this.colTinhTrang.Name = "colTinhTrang";
            this.colTinhTrang.ReadOnly = true;
            // 
            // lblDen
            // 
            this.lblDen.AutoSize = true;
            this.lblDen.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDen.Location = new System.Drawing.Point(224, 157);
            this.lblDen.Name = "lblDen";
            this.lblDen.Size = new System.Drawing.Size(38, 22);
            this.lblDen.TabIndex = 11;
            this.lblDen.Text = "đến";
            // 
            // FrmBanGiaoThietBi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 604);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.btnHuy);
            this.Controls.Add(this.btnXacNhan);
            this.Controls.Add(this.btnKiemTra);
            this.Controls.Add(this.grpGhiChu);
            this.Controls.Add(this.grpChiTiet);
            this.Controls.Add(this.grpThongTinDon);
            this.Controls.Add(this.label1);
            this.Name = "FrmBanGiaoThietBi";
            this.Text = "FrmBanGiaoThietBi";
            this.grpThongTinDon.ResumeLayout(false);
            this.grpThongTinDon.PerformLayout();
            this.grpChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgridChiTietBanGiao)).EndInit();
            this.grpGhiChu.ResumeLayout(false);
            this.grpGhiChu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox grpThongTinDon;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.Label lblNgayBanGiao;
        private System.Windows.Forms.Label lblKhachThue;
        private System.Windows.Forms.Label lblMaDon;
        private System.Windows.Forms.TextBox txtNhanVien;
        private System.Windows.Forms.TextBox txtKhachThue;
        private System.Windows.Forms.DateTimePicker dtpNgayBanGiao;
        private System.Windows.Forms.ComboBox cboMaDon;
        private System.Windows.Forms.GroupBox grpChiTiet;
        private System.Windows.Forms.DataGridView dgridChiTietBanGiao;
        private System.Windows.Forms.GroupBox grpGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnKiemTra;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.TextBox txtDenNgay;
        private System.Windows.Forms.TextBox txtTungay;
        private System.Windows.Forms.Label lblNgayThue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTinhTrang;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Label lblDen;
    }
}