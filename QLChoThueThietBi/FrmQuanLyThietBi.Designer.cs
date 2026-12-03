namespace QLChoThueThietBi
{
    partial class FrmQuanLyThietBi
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
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblMaTB = new System.Windows.Forms.Label();
            this.lblNhomTB = new System.Windows.Forms.Label();
            this.lblBangGia = new System.Windows.Forms.Label();
            this.lblTenTB = new System.Windows.Forms.Label();
            this.lblTinhTrang = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnNgungSuDung = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.txtMaTB = new System.Windows.Forms.TextBox();
            this.txtTenTB = new System.Windows.Forms.TextBox();
            this.cboNhomTB = new System.Windows.Forms.ComboBox();
            this.cboTinhTrang = new System.Windows.Forms.ComboBox();
            this.cboBangGia = new System.Windows.Forms.ComboBox();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.grpDanhSach = new System.Windows.Forms.GroupBox();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgridThietBi = new System.Windows.Forms.DataGridView();
            this.grpThongTin.SuspendLayout();
            this.grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgridThietBi)).BeginInit();
            this.SuspendLayout();
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.txtMoTa);
            this.grpThongTin.Controls.Add(this.cboBangGia);
            this.grpThongTin.Controls.Add(this.cboTinhTrang);
            this.grpThongTin.Controls.Add(this.cboNhomTB);
            this.grpThongTin.Controls.Add(this.txtTenTB);
            this.grpThongTin.Controls.Add(this.txtMaTB);
            this.grpThongTin.Controls.Add(this.btnLamMoi);
            this.grpThongTin.Controls.Add(this.btnNgungSuDung);
            this.grpThongTin.Controls.Add(this.btnSua);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.lblMoTa);
            this.grpThongTin.Controls.Add(this.lblTinhTrang);
            this.grpThongTin.Controls.Add(this.lblTenTB);
            this.grpThongTin.Controls.Add(this.lblBangGia);
            this.grpThongTin.Controls.Add(this.lblNhomTB);
            this.grpThongTin.Controls.Add(this.lblMaTB);
            this.grpThongTin.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongTin.Location = new System.Drawing.Point(33, 88);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Size = new System.Drawing.Size(1165, 285);
            this.grpThongTin.TabIndex = 0;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin thiết bị";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label1.Location = new System.Drawing.Point(430, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(320, 36);
            this.label1.TabIndex = 1;
            this.label1.Text = "BÀN GIAO THIẾT BỊ";
            // 
            // lblMaTB
            // 
            this.lblMaTB.AutoSize = true;
            this.lblMaTB.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaTB.Location = new System.Drawing.Point(20, 52);
            this.lblMaTB.Name = "lblMaTB";
            this.lblMaTB.Size = new System.Drawing.Size(96, 22);
            this.lblMaTB.TabIndex = 0;
            this.lblMaTB.Text = "Mã thiết bị";
            // 
            // lblNhomTB
            // 
            this.lblNhomTB.AutoSize = true;
            this.lblNhomTB.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhomTB.Location = new System.Drawing.Point(20, 121);
            this.lblNhomTB.Name = "lblNhomTB";
            this.lblNhomTB.Size = new System.Drawing.Size(117, 22);
            this.lblNhomTB.TabIndex = 1;
            this.lblNhomTB.Text = "Nhóm thiết bị";
            // 
            // lblBangGia
            // 
            this.lblBangGia.AutoSize = true;
            this.lblBangGia.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBangGia.Location = new System.Drawing.Point(20, 192);
            this.lblBangGia.Name = "lblBangGia";
            this.lblBangGia.Size = new System.Drawing.Size(79, 22);
            this.lblBangGia.TabIndex = 2;
            this.lblBangGia.Text = "Bảng giá";
            // 
            // lblTenTB
            // 
            this.lblTenTB.AutoSize = true;
            this.lblTenTB.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenTB.Location = new System.Drawing.Point(595, 52);
            this.lblTenTB.Name = "lblTenTB";
            this.lblTenTB.Size = new System.Drawing.Size(100, 22);
            this.lblTenTB.TabIndex = 3;
            this.lblTenTB.Text = "Tên thiết bị";
            // 
            // lblTinhTrang
            // 
            this.lblTinhTrang.AutoSize = true;
            this.lblTinhTrang.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTinhTrang.Location = new System.Drawing.Point(595, 121);
            this.lblTinhTrang.Name = "lblTinhTrang";
            this.lblTinhTrang.Size = new System.Drawing.Size(96, 22);
            this.lblTinhTrang.TabIndex = 4;
            this.lblTinhTrang.Text = "Tình Trạng";
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.Location = new System.Drawing.Point(595, 192);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(63, 22);
            this.lblMoTa.TabIndex = 5;
            this.lblMoTa.Text = "Mô Tả";
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnThem.Location = new System.Drawing.Point(145, 244);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 41);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnSua.Location = new System.Drawing.Point(309, 244);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 41);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            // 
            // btnNgungSuDung
            // 
            this.btnNgungSuDung.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnNgungSuDung.Location = new System.Drawing.Point(471, 244);
            this.btnNgungSuDung.Name = "btnNgungSuDung";
            this.btnNgungSuDung.Size = new System.Drawing.Size(157, 41);
            this.btnNgungSuDung.TabIndex = 8;
            this.btnNgungSuDung.Text = "Ngừng sử dụng";
            this.btnNgungSuDung.UseVisualStyleBackColor = false;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnLamMoi.Location = new System.Drawing.Point(709, 244);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(96, 41);
            this.btnLamMoi.TabIndex = 9;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            // 
            // txtMaTB
            // 
            this.txtMaTB.Location = new System.Drawing.Point(173, 47);
            this.txtMaTB.Name = "txtMaTB";
            this.txtMaTB.Size = new System.Drawing.Size(121, 30);
            this.txtMaTB.TabIndex = 10;
            // 
            // txtTenTB
            // 
            this.txtTenTB.Location = new System.Drawing.Point(730, 48);
            this.txtTenTB.Name = "txtTenTB";
            this.txtTenTB.Size = new System.Drawing.Size(121, 30);
            this.txtTenTB.TabIndex = 11;
            // 
            // cboNhomTB
            // 
            this.cboNhomTB.FormattingEnabled = true;
            this.cboNhomTB.Location = new System.Drawing.Point(173, 114);
            this.cboNhomTB.Name = "cboNhomTB";
            this.cboNhomTB.Size = new System.Drawing.Size(121, 31);
            this.cboNhomTB.TabIndex = 12;
            // 
            // cboTinhTrang
            // 
            this.cboTinhTrang.FormattingEnabled = true;
            this.cboTinhTrang.Location = new System.Drawing.Point(730, 121);
            this.cboTinhTrang.Name = "cboTinhTrang";
            this.cboTinhTrang.Size = new System.Drawing.Size(121, 31);
            this.cboTinhTrang.TabIndex = 13;
            // 
            // cboBangGia
            // 
            this.cboBangGia.FormattingEnabled = true;
            this.cboBangGia.Location = new System.Drawing.Point(173, 188);
            this.cboBangGia.Name = "cboBangGia";
            this.cboBangGia.Size = new System.Drawing.Size(121, 31);
            this.cboBangGia.TabIndex = 14;
            // 
            // txtMoTa
            // 
            this.txtMoTa.Location = new System.Drawing.Point(730, 192);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(121, 30);
            this.txtMoTa.TabIndex = 15;
            // 
            // grpDanhSach
            // 
            this.grpDanhSach.Controls.Add(this.dgridThietBi);
            this.grpDanhSach.Controls.Add(this.btnTimKiem);
            this.grpDanhSach.Controls.Add(this.txtTimKiem);
            this.grpDanhSach.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDanhSach.Location = new System.Drawing.Point(33, 401);
            this.grpDanhSach.Name = "grpDanhSach";
            this.grpDanhSach.Size = new System.Drawing.Size(1165, 186);
            this.grpDanhSach.TabIndex = 2;
            this.grpDanhSach.TabStop = false;
            this.grpDanhSach.Text = "Danh sách thiết bị";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(7, 47);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(875, 30);
            this.txtTimKiem.TabIndex = 0;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnTimKiem.Location = new System.Drawing.Point(955, 42);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(75, 35);
            this.btnTimKiem.TabIndex = 1;
            this.btnTimKiem.Text = "Tìm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // dgridThietBi
            // 
            this.dgridThietBi.AllowUserToAddRows = false;
            this.dgridThietBi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgridThietBi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgridThietBi.Location = new System.Drawing.Point(7, 83);
            this.dgridThietBi.MultiSelect = false;
            this.dgridThietBi.Name = "dgridThietBi";
            this.dgridThietBi.ReadOnly = true;
            this.dgridThietBi.RowHeadersWidth = 62;
            this.dgridThietBi.RowTemplate.Height = 28;
            this.dgridThietBi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgridThietBi.Size = new System.Drawing.Size(1152, 97);
            this.dgridThietBi.TabIndex = 2;
            // 
            // FrmQuanLyThietBi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1221, 599);
            this.Controls.Add(this.grpDanhSach);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpThongTin);
            this.Name = "FrmQuanLyThietBi";
            this.Text = "FrmQuanLyThietBi";
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.grpDanhSach.ResumeLayout(false);
            this.grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgridThietBi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Label lblTinhTrang;
        private System.Windows.Forms.Label lblTenTB;
        private System.Windows.Forms.Label lblBangGia;
        private System.Windows.Forms.Label lblNhomTB;
        private System.Windows.Forms.Label lblMaTB;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnNgungSuDung;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.TextBox txtTenTB;
        private System.Windows.Forms.TextBox txtMaTB;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.ComboBox cboBangGia;
        private System.Windows.Forms.ComboBox cboTinhTrang;
        private System.Windows.Forms.ComboBox cboNhomTB;
        private System.Windows.Forms.GroupBox grpDanhSach;
        private System.Windows.Forms.DataGridView dgridThietBi;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
    }
}