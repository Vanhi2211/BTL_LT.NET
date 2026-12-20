namespace QLChoThueThietBi.FrmBaocao
{
    partial class FrmBaocaothuedatra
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label6 = new System.Windows.Forms.Label();
            this.cbotrangthai = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.mskdenngay = new System.Windows.Forms.MaskedTextBox();
            this.msktungay = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.btnluu = new System.Windows.Forms.Button();
            this.btndong = new System.Windows.Forms.Button();
            this.btnlammoi = new System.Windows.Forms.Button();
            this.btninra = new System.Windows.Forms.Button();
            this.btntimkiem = new System.Windows.Forms.Button();
            this.charthopdong = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.charthopdong)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(129, 193);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(290, 20);
            this.label6.TabIndex = 58;
            this.label6.Text = "SỐ LƯỢNG THUÊ THEO TRẠNG THÁI";
            // 
            // cbotrangthai
            // 
            this.cbotrangthai.FormattingEnabled = true;
            this.cbotrangthai.Location = new System.Drawing.Point(710, 126);
            this.cbotrangthai.Name = "cbotrangthai";
            this.cbotrangthai.Size = new System.Drawing.Size(131, 28);
            this.cbotrangthai.TabIndex = 57;
            this.cbotrangthai.SelectedIndexChanged += new System.EventHandler(this.cbotrangthai_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(610, 129);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 20);
            this.label10.TabIndex = 71;
            this.label10.Text = "Trạng thái:";
            // 
            // mskdenngay
            // 
            this.mskdenngay.Location = new System.Drawing.Point(455, 123);
            this.mskdenngay.Mask = "00/00/0000";
            this.mskdenngay.Name = "mskdenngay";
            this.mskdenngay.Size = new System.Drawing.Size(131, 26);
            this.mskdenngay.TabIndex = 69;
            this.mskdenngay.ValidatingType = typeof(System.DateTime);
            // 
            // msktungay
            // 
            this.msktungay.Location = new System.Drawing.Point(204, 120);
            this.msktungay.Mask = "00/00/0000";
            this.msktungay.Name = "msktungay";
            this.msktungay.Size = new System.Drawing.Size(131, 26);
            this.msktungay.TabIndex = 68;
            this.msktungay.ValidatingType = typeof(System.DateTime);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(368, 126);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 20);
            this.label4.TabIndex = 67;
            this.label4.Text = "Đến ngày:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(129, 126);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 20);
            this.label9.TabIndex = 66;
            this.label9.Text = "Từ ngày:";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(133, 226);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(895, 148);
            this.dataGridView1.TabIndex = 65;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.SkyBlue;
            this.label8.Location = new System.Drawing.Point(317, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(550, 48);
            this.label8.TabIndex = 64;
            this.label8.Text = "HỢP ĐỒNG THEO TRẠNG THÁI";
            // 
            // btnluu
            // 
            this.btnluu.BackColor = System.Drawing.Color.SkyBlue;
            this.btnluu.Location = new System.Drawing.Point(921, 586);
            this.btnluu.Name = "btnluu";
            this.btnluu.Size = new System.Drawing.Size(107, 54);
            this.btnluu.TabIndex = 63;
            this.btnluu.Text = "Lưu";
            this.btnluu.UseVisualStyleBackColor = false;
            this.btnluu.Click += new System.EventHandler(this.btnluu_Click);
            // 
            // btndong
            // 
            this.btndong.BackColor = System.Drawing.Color.SkyBlue;
            this.btndong.Location = new System.Drawing.Point(921, 674);
            this.btndong.Name = "btndong";
            this.btndong.Size = new System.Drawing.Size(107, 54);
            this.btndong.TabIndex = 62;
            this.btndong.Text = "Đóng";
            this.btndong.UseVisualStyleBackColor = false;
            this.btndong.Click += new System.EventHandler(this.btndong_Click);
            // 
            // btnlammoi
            // 
            this.btnlammoi.BackColor = System.Drawing.Color.SkyBlue;
            this.btnlammoi.Location = new System.Drawing.Point(921, 398);
            this.btnlammoi.Name = "btnlammoi";
            this.btnlammoi.Size = new System.Drawing.Size(107, 54);
            this.btnlammoi.TabIndex = 61;
            this.btnlammoi.Text = "Làm mới ";
            this.btnlammoi.UseVisualStyleBackColor = false;
            this.btnlammoi.Click += new System.EventHandler(this.btnlammoi_Click);
            // 
            // btninra
            // 
            this.btninra.BackColor = System.Drawing.Color.SkyBlue;
            this.btninra.Location = new System.Drawing.Point(921, 493);
            this.btninra.Name = "btninra";
            this.btninra.Size = new System.Drawing.Size(107, 54);
            this.btninra.TabIndex = 60;
            this.btninra.Text = "In ra";
            this.btninra.UseVisualStyleBackColor = false;
            this.btninra.Click += new System.EventHandler(this.btninra_Click);
            // 
            // btntimkiem
            // 
            this.btntimkiem.BackColor = System.Drawing.Color.SkyBlue;
            this.btntimkiem.Location = new System.Drawing.Point(860, 120);
            this.btntimkiem.Name = "btntimkiem";
            this.btntimkiem.Size = new System.Drawing.Size(123, 48);
            this.btntimkiem.TabIndex = 73;
            this.btntimkiem.Text = "Tìm kiếm";
            this.btntimkiem.UseVisualStyleBackColor = false;
            this.btntimkiem.Click += new System.EventHandler(this.btntimkiem_Click);
            // 
            // charthopdong
            // 
            chartArea2.Name = "ChartArea1";
            this.charthopdong.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.charthopdong.Legends.Add(legend2);
            this.charthopdong.Location = new System.Drawing.Point(133, 398);
            this.charthopdong.Name = "charthopdong";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.charthopdong.Series.Add(series2);
            this.charthopdong.Size = new System.Drawing.Size(782, 330);
            this.charthopdong.TabIndex = 72;
            this.charthopdong.Text = "chart1";
            // 
            // FrmBaocaothuedatra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1132, 751);
            this.Controls.Add(this.charthopdong);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btntimkiem);
            this.Controls.Add(this.cbotrangthai);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.mskdenngay);
            this.Controls.Add(this.msktungay);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnluu);
            this.Controls.Add(this.btndong);
            this.Controls.Add(this.btnlammoi);
            this.Controls.Add(this.btninra);
            this.Name = "FrmBaocaothuedatra";
            this.Text = "FrmBaocaothuedatra";
            this.Load += new System.EventHandler(this.FrmBaocaothuedatra_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.charthopdong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbotrangthai;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.MaskedTextBox mskdenngay;
        private System.Windows.Forms.MaskedTextBox msktungay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnluu;
        private System.Windows.Forms.Button btndong;
        private System.Windows.Forms.Button btnlammoi;
        private System.Windows.Forms.Button btninra;
        private System.Windows.Forms.Button btntimkiem;
        private System.Windows.Forms.DataVisualization.Charting.Chart charthopdong;
    }
}
