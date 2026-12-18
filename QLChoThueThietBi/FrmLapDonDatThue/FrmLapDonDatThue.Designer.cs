namespace QLChoThueThietBi.FrmLapDonDatThue
{
    partial class FrmLapDonDatThue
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
            this.grpThongtindon = new System.Windows.Forms.GroupBox();
            this.mskNgaytra = new System.Windows.Forms.MaskedTextBox();
            this.mskNgaythue = new System.Windows.Forms.MaskedTextBox();
            this.cboNhanvien = new System.Windows.Forms.ComboBox();
            this.cboKhachthue = new System.Windows.Forms.ComboBox();
            this.txtTiencoc = new System.Windows.Forms.TextBox();
            this.txtMadondat = new System.Windows.Forms.TextBox();
            this.lblTiencoc = new System.Windows.Forms.Label();
            this.lblNgaytra = new System.Windows.Forms.Label();
            this.lblNgaythue = new System.Windows.Forms.Label();
            this.lblNhanvien = new System.Windows.Forms.Label();
            this.lblKhachthue = new System.Windows.Forms.Label();
            this.lblMadondat = new System.Windows.Forms.Label();
            this.cboThietbi = new System.Windows.Forms.ComboBox();
            this.grpChonthietbivakiemtralichtr = new System.Windows.Forms.GroupBox();
            this.txtDongia = new System.Windows.Forms.TextBox();
            this.btnKiemtralichtrong = new System.Windows.Forms.Button();
            this.lblDongiacuthe = new System.Windows.Forms.Label();
            this.lblDongia = new System.Windows.Forms.Label();
            this.lblThietbi = new System.Windows.Forms.Label();
            this.btnThemvaodon = new System.Windows.Forms.Button();
            this.grpChitietthietbithue = new System.Windows.Forms.GroupBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvChitietthietbithue = new System.Windows.Forms.DataGridView();
            this.lblTongtiendatthue = new System.Windows.Forms.Label();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.btnLuudondatthue = new System.Windows.Forms.Button();
            this.btnHuydondat = new System.Windows.Forms.Button();
            this.txtTongtiendatthue = new System.Windows.Forms.TextBox();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpThongtindon.SuspendLayout();
            this.grpChonthietbivakiemtralichtr.SuspendLayout();
            this.grpChitietthietbithue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChitietthietbithue)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongtindon
            // 
            this.grpThongtindon.Controls.Add(this.mskNgaytra);
            this.grpThongtindon.Controls.Add(this.mskNgaythue);
            this.grpThongtindon.Controls.Add(this.cboNhanvien);
            this.grpThongtindon.Controls.Add(this.cboKhachthue);
            this.grpThongtindon.Controls.Add(this.txtTiencoc);
            this.grpThongtindon.Controls.Add(this.txtMadondat);
            this.grpThongtindon.Controls.Add(this.lblTiencoc);
            this.grpThongtindon.Controls.Add(this.lblNgaytra);
            this.grpThongtindon.Controls.Add(this.lblNgaythue);
            this.grpThongtindon.Controls.Add(this.lblNhanvien);
            this.grpThongtindon.Controls.Add(this.lblKhachthue);
            this.grpThongtindon.Controls.Add(this.lblMadondat);
            this.grpThongtindon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongtindon.Location = new System.Drawing.Point(18, 3);
            this.grpThongtindon.Name = "grpThongtindon";
            this.grpThongtindon.Size = new System.Drawing.Size(773, 148);
            this.grpThongtindon.TabIndex = 0;
            this.grpThongtindon.TabStop = false;
            this.grpThongtindon.Text = "Thông tin đơn đặt thuê";
            // 
            // mskNgaytra
            // 
            this.mskNgaytra.Location = new System.Drawing.Point(511, 75);
            this.mskNgaytra.Mask = "00/00/0000 90:00";
            this.mskNgaytra.Name = "mskNgaytra";
            this.mskNgaytra.Size = new System.Drawing.Size(125, 24);
            this.mskNgaytra.TabIndex = 11;
            this.mskNgaytra.ValidatingType = typeof(System.DateTime);
            // 
            // mskNgaythue
            // 
            this.mskNgaythue.Location = new System.Drawing.Point(516, 42);
            this.mskNgaythue.Mask = "00/00/0000 90:00";
            this.mskNgaythue.Name = "mskNgaythue";
            this.mskNgaythue.Size = new System.Drawing.Size(125, 24);
            this.mskNgaythue.TabIndex = 10;
            this.mskNgaythue.ValidatingType = typeof(System.DateTime);
            // 
            // cboNhanvien
            // 
            this.cboNhanvien.FormattingEnabled = true;
            this.cboNhanvien.Location = new System.Drawing.Point(94, 112);
            this.cboNhanvien.Name = "cboNhanvien";
            this.cboNhanvien.Size = new System.Drawing.Size(130, 26);
            this.cboNhanvien.TabIndex = 9;
            // 
            // cboKhachthue
            // 
            this.cboKhachthue.FormattingEnabled = true;
            this.cboKhachthue.Location = new System.Drawing.Point(94, 75);
            this.cboKhachthue.Name = "cboKhachthue";
            this.cboKhachthue.Size = new System.Drawing.Size(130, 26);
            this.cboKhachthue.TabIndex = 8;
            // 
            // txtTiencoc
            // 
            this.txtTiencoc.Location = new System.Drawing.Point(511, 115);
            this.txtTiencoc.Name = "txtTiencoc";
            this.txtTiencoc.Size = new System.Drawing.Size(140, 24);
            this.txtTiencoc.TabIndex = 7;
            // 
            // txtMadondat
            // 
            this.txtMadondat.Location = new System.Drawing.Point(94, 39);
            this.txtMadondat.Name = "txtMadondat";
            this.txtMadondat.Size = new System.Drawing.Size(140, 24);
            this.txtMadondat.TabIndex = 6;
            // 
            // lblTiencoc
            // 
            this.lblTiencoc.AutoSize = true;
            this.lblTiencoc.Location = new System.Drawing.Point(421, 115);
            this.lblTiencoc.Name = "lblTiencoc";
            this.lblTiencoc.Size = new System.Drawing.Size(65, 18);
            this.lblTiencoc.TabIndex = 5;
            this.lblTiencoc.Text = "Tiền cọc";
            // 
            // lblNgaytra
            // 
            this.lblNgaytra.AutoSize = true;
            this.lblNgaytra.Location = new System.Drawing.Point(421, 78);
            this.lblNgaytra.Name = "lblNgaytra";
            this.lblNgaytra.Size = new System.Drawing.Size(63, 18);
            this.lblNgaytra.TabIndex = 4;
            this.lblNgaytra.Text = "Ngày trả";
            // 
            // lblNgaythue
            // 
            this.lblNgaythue.AutoSize = true;
            this.lblNgaythue.Location = new System.Drawing.Point(421, 42);
            this.lblNgaythue.Name = "lblNgaythue";
            this.lblNgaythue.Size = new System.Drawing.Size(74, 18);
            this.lblNgaythue.TabIndex = 3;
            this.lblNgaythue.Text = "Ngày thuê";
            // 
            // lblNhanvien
            // 
            this.lblNhanvien.AutoSize = true;
            this.lblNhanvien.Location = new System.Drawing.Point(6, 113);
            this.lblNhanvien.Name = "lblNhanvien";
            this.lblNhanvien.Size = new System.Drawing.Size(73, 18);
            this.lblNhanvien.TabIndex = 2;
            this.lblNhanvien.Text = "Nhân viên";
            // 
            // lblKhachthue
            // 
            this.lblKhachthue.AutoSize = true;
            this.lblKhachthue.Location = new System.Drawing.Point(6, 78);
            this.lblKhachthue.Name = "lblKhachthue";
            this.lblKhachthue.Size = new System.Drawing.Size(82, 18);
            this.lblKhachthue.TabIndex = 1;
            this.lblKhachthue.Text = "Khách thuê";
            // 
            // lblMadondat
            // 
            this.lblMadondat.AutoSize = true;
            this.lblMadondat.Location = new System.Drawing.Point(6, 39);
            this.lblMadondat.Name = "lblMadondat";
            this.lblMadondat.Size = new System.Drawing.Size(82, 18);
            this.lblMadondat.TabIndex = 0;
            this.lblMadondat.Text = "Mã đơn đặt";
            // 
            // cboThietbi
            // 
            this.cboThietbi.FormattingEnabled = true;
            this.cboThietbi.Location = new System.Drawing.Point(67, 29);
            this.cboThietbi.Name = "cboThietbi";
            this.cboThietbi.Size = new System.Drawing.Size(130, 26);
            this.cboThietbi.TabIndex = 10;
            // 
            // grpChonthietbivakiemtralichtr
            // 
            this.grpChonthietbivakiemtralichtr.Controls.Add(this.txtDongia);
            this.grpChonthietbivakiemtralichtr.Controls.Add(this.btnKiemtralichtrong);
            this.grpChonthietbivakiemtralichtr.Controls.Add(this.lblDongiacuthe);
            this.grpChonthietbivakiemtralichtr.Controls.Add(this.cboThietbi);
            this.grpChonthietbivakiemtralichtr.Controls.Add(this.lblDongia);
            this.grpChonthietbivakiemtralichtr.Controls.Add(this.lblThietbi);
            this.grpChonthietbivakiemtralichtr.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpChonthietbivakiemtralichtr.Location = new System.Drawing.Point(12, 157);
            this.grpChonthietbivakiemtralichtr.Name = "grpChonthietbivakiemtralichtr";
            this.grpChonthietbivakiemtralichtr.Size = new System.Drawing.Size(779, 129);
            this.grpChonthietbivakiemtralichtr.TabIndex = 11;
            this.grpChonthietbivakiemtralichtr.TabStop = false;
            this.grpChonthietbivakiemtralichtr.Text = "Chọn thiết bị và kiểm tra lịch trống";
            // 
            // txtDongia
            // 
            this.txtDongia.Location = new System.Drawing.Point(71, 72);
            this.txtDongia.Name = "txtDongia";
            this.txtDongia.Size = new System.Drawing.Size(126, 24);
            this.txtDongia.TabIndex = 15;
            // 
            // btnKiemtralichtrong
            // 
            this.btnKiemtralichtrong.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnKiemtralichtrong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKiemtralichtrong.Location = new System.Drawing.Point(568, 84);
            this.btnKiemtralichtrong.Name = "btnKiemtralichtrong";
            this.btnKiemtralichtrong.Size = new System.Drawing.Size(163, 39);
            this.btnKiemtralichtrong.TabIndex = 12;
            this.btnKiemtralichtrong.Text = "Kiểm tra lịch trống";
            this.btnKiemtralichtrong.UseVisualStyleBackColor = false;
            this.btnKiemtralichtrong.Click += new System.EventHandler(this.btnKiemTraLichTrong_Click);
            // 
            // lblDongiacuthe
            // 
            this.lblDongiacuthe.AutoSize = true;
            this.lblDongiacuthe.Location = new System.Drawing.Point(214, 75);
            this.lblDongiacuthe.Name = "lblDongiacuthe";
            this.lblDongiacuthe.Size = new System.Drawing.Size(74, 18);
            this.lblDongiacuthe.TabIndex = 3;
            this.lblDongiacuthe.Text = "VND/ngày";
            // 
            // lblDongia
            // 
            this.lblDongia.AutoSize = true;
            this.lblDongia.Location = new System.Drawing.Point(6, 72);
            this.lblDongia.Name = "lblDongia";
            this.lblDongia.Size = new System.Drawing.Size(59, 18);
            this.lblDongia.TabIndex = 2;
            this.lblDongia.Text = "Đơn giá";
            // 
            // lblThietbi
            // 
            this.lblThietbi.AutoSize = true;
            this.lblThietbi.Location = new System.Drawing.Point(6, 32);
            this.lblThietbi.Name = "lblThietbi";
            this.lblThietbi.Size = new System.Drawing.Size(55, 18);
            this.lblThietbi.TabIndex = 0;
            this.lblThietbi.Text = "Thiết bị";
            // 
            // btnThemvaodon
            // 
            this.btnThemvaodon.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.btnThemvaodon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThemvaodon.Location = new System.Drawing.Point(48, 563);
            this.btnThemvaodon.Name = "btnThemvaodon";
            this.btnThemvaodon.Size = new System.Drawing.Size(146, 43);
            this.btnThemvaodon.TabIndex = 13;
            this.btnThemvaodon.Text = "Thêm vào đơn";
            this.btnThemvaodon.UseVisualStyleBackColor = false;
            this.btnThemvaodon.Click += new System.EventHandler(this.btnThemVaoDon_Click);
            // 
            // grpChitietthietbithue
            // 
            this.grpChitietthietbithue.Controls.Add(this.btnXoa);
            this.grpChitietthietbithue.Controls.Add(this.dgvChitietthietbithue);
            this.grpChitietthietbithue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpChitietthietbithue.Location = new System.Drawing.Point(12, 292);
            this.grpChitietthietbithue.Name = "grpChitietthietbithue";
            this.grpChitietthietbithue.Size = new System.Drawing.Size(779, 264);
            this.grpChitietthietbithue.TabIndex = 12;
            this.grpChitietthietbithue.TabStop = false;
            this.grpChitietthietbithue.Text = "Chi tiết thiết bị thuê";
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(616, 219);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(93, 39);
            this.btnXoa.TabIndex = 16;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // dgvChitietthietbithue
            // 
            this.dgvChitietthietbithue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChitietthietbithue.Location = new System.Drawing.Point(89, 37);
            this.dgvChitietthietbithue.Name = "dgvChitietthietbithue";
            this.dgvChitietthietbithue.RowHeadersWidth = 51;
            this.dgvChitietthietbithue.RowTemplate.Height = 24;
            this.dgvChitietthietbithue.Size = new System.Drawing.Size(633, 176);
            this.dgvChitietthietbithue.TabIndex = 0;
            // 
            // lblTongtiendatthue
            // 
            this.lblTongtiendatthue.AutoSize = true;
            this.lblTongtiendatthue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongtiendatthue.Location = new System.Drawing.Point(648, 577);
            this.lblTongtiendatthue.Name = "lblTongtiendatthue";
            this.lblTongtiendatthue.Size = new System.Drawing.Size(143, 18);
            this.lblTongtiendatthue.TabIndex = 1;
            this.lblTongtiendatthue.Text = "Tổng tiền đặt thuê";
            // 
            // btnLammoi
            // 
            this.btnLammoi.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnLammoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLammoi.Location = new System.Drawing.Point(464, 563);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(117, 46);
            this.btnLammoi.TabIndex = 13;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = false;
            this.btnLammoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnLuudondatthue
            // 
            this.btnLuudondatthue.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnLuudondatthue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuudondatthue.Location = new System.Drawing.Point(49, 631);
            this.btnLuudondatthue.Name = "btnLuudondatthue";
            this.btnLuudondatthue.Size = new System.Drawing.Size(145, 43);
            this.btnLuudondatthue.TabIndex = 14;
            this.btnLuudondatthue.Text = "Lưu đơn đặt thuê";
            this.btnLuudondatthue.UseVisualStyleBackColor = false;
            this.btnLuudondatthue.Click += new System.EventHandler(this.btnLuuDon_Click);
            // 
            // btnHuydondat
            // 
            this.btnHuydondat.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnHuydondat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuydondat.Location = new System.Drawing.Point(251, 562);
            this.btnHuydondat.Name = "btnHuydondat";
            this.btnHuydondat.Size = new System.Drawing.Size(145, 45);
            this.btnHuydondat.TabIndex = 15;
            this.btnHuydondat.Text = "Hủy đơn đặt";
            this.btnHuydondat.UseVisualStyleBackColor = false;
            this.btnHuydondat.Click += new System.EventHandler(this.btnHuyDon_Click);
            // 
            // txtTongtiendatthue
            // 
            this.txtTongtiendatthue.Location = new System.Drawing.Point(822, 574);
            this.txtTongtiendatthue.Name = "txtTongtiendatthue";
            this.txtTongtiendatthue.Size = new System.Drawing.Size(126, 22);
            this.txtTongtiendatthue.TabIndex = 16;
            // 
            // btnDong
            // 
            this.btnDong.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDong.Location = new System.Drawing.Point(251, 631);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(145, 43);
            this.btnDong.TabIndex = 17;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // FrmLapDonDatThue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(970, 688);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.txtTongtiendatthue);
            this.Controls.Add(this.btnHuydondat);
            this.Controls.Add(this.lblTongtiendatthue);
            this.Controls.Add(this.btnThemvaodon);
            this.Controls.Add(this.btnLuudondatthue);
            this.Controls.Add(this.btnLammoi);
            this.Controls.Add(this.grpChitietthietbithue);
            this.Controls.Add(this.grpChonthietbivakiemtralichtr);
            this.Controls.Add(this.grpThongtindon);
            this.Name = "FrmLapDonDatThue";
            this.Text = "FrmLapDonDatThue";
            this.grpThongtindon.ResumeLayout(false);
            this.grpThongtindon.PerformLayout();
            this.grpChonthietbivakiemtralichtr.ResumeLayout(false);
            this.grpChonthietbivakiemtralichtr.PerformLayout();
            this.grpChitietthietbithue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChitietthietbithue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongtindon;
        private System.Windows.Forms.Label lblTiencoc;
        private System.Windows.Forms.Label lblNgaytra;
        private System.Windows.Forms.Label lblNgaythue;
        private System.Windows.Forms.Label lblNhanvien;
        private System.Windows.Forms.Label lblKhachthue;
        private System.Windows.Forms.Label lblMadondat;
        private System.Windows.Forms.TextBox txtTiencoc;
        private System.Windows.Forms.TextBox txtMadondat;
        private System.Windows.Forms.MaskedTextBox mskNgaytra;
        private System.Windows.Forms.MaskedTextBox mskNgaythue;
        private System.Windows.Forms.ComboBox cboNhanvien;
        private System.Windows.Forms.ComboBox cboKhachthue;
        private System.Windows.Forms.ComboBox cboThietbi;
        private System.Windows.Forms.GroupBox grpChonthietbivakiemtralichtr;
        private System.Windows.Forms.Label lblDongiacuthe;
        private System.Windows.Forms.Label lblDongia;
        private System.Windows.Forms.Label lblThietbi;
        private System.Windows.Forms.Button btnThemvaodon;
        private System.Windows.Forms.Button btnKiemtralichtrong;
        private System.Windows.Forms.GroupBox grpChitietthietbithue;
        private System.Windows.Forms.Label lblTongtiendatthue;
        private System.Windows.Forms.DataGridView dgvChitietthietbithue;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Button btnLuudondatthue;
        private System.Windows.Forms.Button btnHuydondat;
        private System.Windows.Forms.TextBox txtDongia;
        private System.Windows.Forms.TextBox txtTongtiendatthue;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnDong;
    }
}