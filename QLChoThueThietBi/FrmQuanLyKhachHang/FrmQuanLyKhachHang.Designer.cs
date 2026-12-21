namespace QLChoThueThietBi.FrmQuanLyKhachHang
{
    partial class FrmQuanLyKhachHang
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
            this.lblQuanlykhachhang = new System.Windows.Forms.Label();
            this.grpThongtinkhachhang = new System.Windows.Forms.GroupBox();
            this.btnDong = new System.Windows.Forms.Button();
            this.btnLammoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.txtDiachi = new System.Windows.Forms.TextBox();
            this.txtCCCD = new System.Windows.Forms.TextBox();
            this.txtTenkhachthue = new System.Windows.Forms.TextBox();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.txtMaKH = new System.Windows.Forms.TextBox();
            this.lblDiachi = new System.Windows.Forms.Label();
            this.lblCCCD = new System.Windows.Forms.Label();
            this.lblSDT = new System.Windows.Forms.Label();
            this.lblTenkhachthue = new System.Windows.Forms.Label();
            this.lblMaKH = new System.Windows.Forms.Label();
            this.grpDanhsachkhachthue = new System.Windows.Forms.GroupBox();
            this.dgvDanhsachkhachthue = new System.Windows.Forms.DataGridView();
            this.btnTim = new System.Windows.Forms.Button();
            this.txtTimkiem = new System.Windows.Forms.TextBox();
            this.lblTimkiem = new System.Windows.Forms.Label();
            this.btnLuu = new System.Windows.Forms.Button();
            this.grpThongtinkhachhang.SuspendLayout();
            this.grpDanhsachkhachthue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhsachkhachthue)).BeginInit();
            this.SuspendLayout();
            // 
            // lblQuanlykhachhang
            // 
            this.lblQuanlykhachhang.AutoSize = true;
            this.lblQuanlykhachhang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuanlykhachhang.Location = new System.Drawing.Point(342, 28);
            this.lblQuanlykhachhang.Name = "lblQuanlykhachhang";
            this.lblQuanlykhachhang.Size = new System.Drawing.Size(205, 25);
            this.lblQuanlykhachhang.TabIndex = 0;
            this.lblQuanlykhachhang.Text = "Quản lý khách hàng";
            // 
            // grpThongtinkhachhang
            // 
            this.grpThongtinkhachhang.Controls.Add(this.btnLuu);
            this.grpThongtinkhachhang.Controls.Add(this.btnDong);
            this.grpThongtinkhachhang.Controls.Add(this.btnLammoi);
            this.grpThongtinkhachhang.Controls.Add(this.btnXoa);
            this.grpThongtinkhachhang.Controls.Add(this.btnSua);
            this.grpThongtinkhachhang.Controls.Add(this.btnThem);
            this.grpThongtinkhachhang.Controls.Add(this.txtDiachi);
            this.grpThongtinkhachhang.Controls.Add(this.txtCCCD);
            this.grpThongtinkhachhang.Controls.Add(this.txtTenkhachthue);
            this.grpThongtinkhachhang.Controls.Add(this.txtSDT);
            this.grpThongtinkhachhang.Controls.Add(this.txtMaKH);
            this.grpThongtinkhachhang.Controls.Add(this.lblDiachi);
            this.grpThongtinkhachhang.Controls.Add(this.lblCCCD);
            this.grpThongtinkhachhang.Controls.Add(this.lblSDT);
            this.grpThongtinkhachhang.Controls.Add(this.lblTenkhachthue);
            this.grpThongtinkhachhang.Controls.Add(this.lblMaKH);
            this.grpThongtinkhachhang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpThongtinkhachhang.Location = new System.Drawing.Point(22, 67);
            this.grpThongtinkhachhang.Name = "grpThongtinkhachhang";
            this.grpThongtinkhachhang.Size = new System.Drawing.Size(402, 427);
            this.grpThongtinkhachhang.TabIndex = 1;
            this.grpThongtinkhachhang.TabStop = false;
            this.grpThongtinkhachhang.Text = "Thông tin khách hàng";
            // 
            // btnDong
            // 
            this.btnDong.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnDong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDong.Location = new System.Drawing.Point(160, 374);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(75, 33);
            this.btnDong.TabIndex = 14;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // btnLammoi
            // 
            this.btnLammoi.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnLammoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLammoi.Location = new System.Drawing.Point(268, 374);
            this.btnLammoi.Name = "btnLammoi";
            this.btnLammoi.Size = new System.Drawing.Size(111, 33);
            this.btnLammoi.TabIndex = 13;
            this.btnLammoi.Text = "Làm mới";
            this.btnLammoi.UseVisualStyleBackColor = false;
            this.btnLammoi.Click += new System.EventHandler(this.btnLam_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(42, 374);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 33);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Location = new System.Drawing.Point(268, 310);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 33);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnThem.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.Location = new System.Drawing.Point(42, 310);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 33);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // txtDiachi
            // 
            this.txtDiachi.Location = new System.Drawing.Point(130, 234);
            this.txtDiachi.Name = "txtDiachi";
            this.txtDiachi.Size = new System.Drawing.Size(195, 24);
            this.txtDiachi.TabIndex = 9;
            // 
            // txtCCCD
            // 
            this.txtCCCD.Location = new System.Drawing.Point(130, 193);
            this.txtCCCD.Name = "txtCCCD";
            this.txtCCCD.Size = new System.Drawing.Size(195, 24);
            this.txtCCCD.TabIndex = 8;
            // 
            // txtTenkhachthue
            // 
            this.txtTenkhachthue.Location = new System.Drawing.Point(130, 92);
            this.txtTenkhachthue.Name = "txtTenkhachthue";
            this.txtTenkhachthue.Size = new System.Drawing.Size(195, 24);
            this.txtTenkhachthue.TabIndex = 7;
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(130, 144);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(195, 24);
            this.txtSDT.TabIndex = 6;
            // 
            // txtMaKH
            // 
            this.txtMaKH.Location = new System.Drawing.Point(130, 51);
            this.txtMaKH.Name = "txtMaKH";
            this.txtMaKH.Size = new System.Drawing.Size(195, 24);
            this.txtMaKH.TabIndex = 5;
            // 
            // lblDiachi
            // 
            this.lblDiachi.AutoSize = true;
            this.lblDiachi.Location = new System.Drawing.Point(7, 234);
            this.lblDiachi.Name = "lblDiachi";
            this.lblDiachi.Size = new System.Drawing.Size(53, 18);
            this.lblDiachi.TabIndex = 4;
            this.lblDiachi.Text = "Địa chỉ";
            this.lblDiachi.Click += new System.EventHandler(this.lblDiachi_Click);
            // 
            // lblCCCD
            // 
            this.lblCCCD.AutoSize = true;
            this.lblCCCD.Location = new System.Drawing.Point(8, 196);
            this.lblCCCD.Name = "lblCCCD";
            this.lblCCCD.Size = new System.Drawing.Size(52, 18);
            this.lblCCCD.TabIndex = 3;
            this.lblCCCD.Text = "CCCD";
            // 
            // lblSDT
            // 
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(8, 147);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(94, 18);
            this.lblSDT.TabIndex = 2;
            this.lblSDT.Text = "Số điện thoại";
            // 
            // lblTenkhachthue
            // 
            this.lblTenkhachthue.AutoSize = true;
            this.lblTenkhachthue.Location = new System.Drawing.Point(8, 92);
            this.lblTenkhachthue.Name = "lblTenkhachthue";
            this.lblTenkhachthue.Size = new System.Drawing.Size(109, 18);
            this.lblTenkhachthue.TabIndex = 1;
            this.lblTenkhachthue.Text = "Tên khách thuê";
            // 
            // lblMaKH
            // 
            this.lblMaKH.AutoSize = true;
            this.lblMaKH.Location = new System.Drawing.Point(8, 51);
            this.lblMaKH.Name = "lblMaKH";
            this.lblMaKH.Size = new System.Drawing.Size(54, 18);
            this.lblMaKH.TabIndex = 0;
            this.lblMaKH.Text = "Mã KH";
            // 
            // grpDanhsachkhachthue
            // 
            this.grpDanhsachkhachthue.Controls.Add(this.dgvDanhsachkhachthue);
            this.grpDanhsachkhachthue.Controls.Add(this.btnTim);
            this.grpDanhsachkhachthue.Controls.Add(this.txtTimkiem);
            this.grpDanhsachkhachthue.Controls.Add(this.lblTimkiem);
            this.grpDanhsachkhachthue.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDanhsachkhachthue.Location = new System.Drawing.Point(504, 67);
            this.grpDanhsachkhachthue.Name = "grpDanhsachkhachthue";
            this.grpDanhsachkhachthue.Size = new System.Drawing.Size(437, 427);
            this.grpDanhsachkhachthue.TabIndex = 2;
            this.grpDanhsachkhachthue.TabStop = false;
            this.grpDanhsachkhachthue.Text = "Danh sách khách thuê";
            // 
            // dgvDanhsachkhachthue
            // 
            this.dgvDanhsachkhachthue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhsachkhachthue.Location = new System.Drawing.Point(9, 92);
            this.dgvDanhsachkhachthue.Name = "dgvDanhsachkhachthue";
            this.dgvDanhsachkhachthue.RowHeadersWidth = 51;
            this.dgvDanhsachkhachthue.RowTemplate.Height = 24;
            this.dgvDanhsachkhachthue.Size = new System.Drawing.Size(422, 315);
            this.dgvDanhsachkhachthue.TabIndex = 3;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnTim.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.Location = new System.Drawing.Point(326, 36);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(75, 31);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // txtTimkiem
            // 
            this.txtTimkiem.Location = new System.Drawing.Point(101, 36);
            this.txtTimkiem.Name = "txtTimkiem";
            this.txtTimkiem.Size = new System.Drawing.Size(186, 24);
            this.txtTimkiem.TabIndex = 1;
            // 
            // lblTimkiem
            // 
            this.lblTimkiem.AutoSize = true;
            this.lblTimkiem.Location = new System.Drawing.Point(6, 39);
            this.lblTimkiem.Name = "lblTimkiem";
            this.lblTimkiem.Size = new System.Drawing.Size(69, 18);
            this.lblTimkiem.TabIndex = 0;
            this.lblTimkiem.Text = "Tìm kiếm";
            // 
            // btnLuu
            // 
            this.btnLuu.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Location = new System.Drawing.Point(160, 310);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(75, 33);
            this.btnLuu.TabIndex = 15;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // FrmQuanLyKhachHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(989, 529);
            this.Controls.Add(this.grpDanhsachkhachthue);
            this.Controls.Add(this.grpThongtinkhachhang);
            this.Controls.Add(this.lblQuanlykhachhang);
            this.Name = "FrmQuanLyKhachHang";
            this.Text = "FrmQuanLyKhachHang";
            this.Load += new System.EventHandler(this.FrmQuanLyKhachHang_Load);
            this.grpThongtinkhachhang.ResumeLayout(false);
            this.grpThongtinkhachhang.PerformLayout();
            this.grpDanhsachkhachthue.ResumeLayout(false);
            this.grpDanhsachkhachthue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhsachkhachthue)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblQuanlykhachhang;
        private System.Windows.Forms.GroupBox grpThongtinkhachhang;
        private System.Windows.Forms.TextBox txtDiachi;
        private System.Windows.Forms.TextBox txtCCCD;
        private System.Windows.Forms.TextBox txtTenkhachthue;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.TextBox txtMaKH;
        private System.Windows.Forms.Label lblDiachi;
        private System.Windows.Forms.Label lblCCCD;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Label lblTenkhachthue;
        private System.Windows.Forms.Label lblMaKH;
        private System.Windows.Forms.Button btnLammoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.GroupBox grpDanhsachkhachthue;
        private System.Windows.Forms.DataGridView dgvDanhsachkhachthue;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TextBox txtTimkiem;
        private System.Windows.Forms.Label lblTimkiem;
        private System.Windows.Forms.Button btnDong;
        private System.Windows.Forms.Button btnLuu;
    }
}