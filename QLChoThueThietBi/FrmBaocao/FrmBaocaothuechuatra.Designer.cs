using System;

namespace QLChoThueThietBi.FrmBaocao
{
    partial class FrmBaocaothuechuatra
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.btnluu = new System.Windows.Forms.Button();
            this.btndong = new System.Windows.Forms.Button();
            this.btnlammoi = new System.Windows.Forms.Button();
            this.btninra = new System.Windows.Forms.Button();
            this.mskdenngay = new System.Windows.Forms.MaskedTextBox();
            this.msktungay = new System.Windows.Forms.MaskedTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.cbokhachhang = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tongtienphattrehan = new System.Windows.Forms.TextBox();
            this.txttongthoigiantre = new System.Windows.Forms.TextBox();
            this.txttongsodontrehan = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(122, 204);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(921, 188);
            this.dataGridView1.TabIndex = 50;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.SkyBlue;
            this.label8.Location = new System.Drawing.Point(252, 42);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(655, 48);
            this.label8.TabIndex = 49;
            this.label8.Text = "DANH SÁCH THUÊ THIẾT BỊ TRỄ HẠN";
            // 
            // btnluu
            // 
            this.btnluu.BackColor = System.Drawing.Color.SkyBlue;
            this.btnluu.Location = new System.Drawing.Point(608, 678);
            this.btnluu.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnluu.Name = "btnluu";
            this.btnluu.Size = new System.Drawing.Size(83, 54);
            this.btnluu.TabIndex = 48;
            this.btnluu.Text = "Lưu";
            this.btnluu.UseVisualStyleBackColor = false;
            this.btnluu.Click += new System.EventHandler(this.btnluu_Click);
            // 
            // btndong
            // 
            this.btndong.BackColor = System.Drawing.Color.SkyBlue;
            this.btndong.Location = new System.Drawing.Point(780, 678);
            this.btndong.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btndong.Name = "btndong";
            this.btndong.Size = new System.Drawing.Size(83, 54);
            this.btndong.TabIndex = 47;
            this.btndong.Text = "Đóng";
            this.btndong.UseVisualStyleBackColor = false;
            this.btndong.Click += new System.EventHandler(this.btndong_Click);
            // 
            // btnlammoi
            // 
            this.btnlammoi.BackColor = System.Drawing.Color.SkyBlue;
            this.btnlammoi.Location = new System.Drawing.Point(260, 678);
            this.btnlammoi.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnlammoi.Name = "btnlammoi";
            this.btnlammoi.Size = new System.Drawing.Size(83, 54);
            this.btnlammoi.TabIndex = 46;
            this.btnlammoi.Text = "Làm mới ";
            this.btnlammoi.UseVisualStyleBackColor = false;
            this.btnlammoi.Click += new System.EventHandler(this.btnlammoi_Click);
            // 
            // btninra
            // 
            this.btninra.BackColor = System.Drawing.Color.SkyBlue;
            this.btninra.Location = new System.Drawing.Point(432, 678);
            this.btninra.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btninra.Name = "btninra";
            this.btninra.Size = new System.Drawing.Size(83, 54);
            this.btninra.TabIndex = 45;
            this.btninra.Text = "In ra";
            this.btninra.UseVisualStyleBackColor = false;
            this.btninra.Click += new System.EventHandler(this.btninra_Click);
            // 
            // mskdenngay
            // 
            this.mskdenngay.Location = new System.Drawing.Point(448, 138);
            this.mskdenngay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mskdenngay.Mask = "00/00/0000";
            this.mskdenngay.Name = "mskdenngay";
            this.mskdenngay.Size = new System.Drawing.Size(131, 26);
            this.mskdenngay.TabIndex = 54;
            this.mskdenngay.ValidatingType = typeof(System.DateTime);
            // 
            // msktungay
            // 
            this.msktungay.Location = new System.Drawing.Point(197, 134);
            this.msktungay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.msktungay.Mask = "00/00/0000";
            this.msktungay.Name = "msktungay";
            this.msktungay.Size = new System.Drawing.Size(131, 26);
            this.msktungay.TabIndex = 53;
            this.msktungay.ValidatingType = typeof(System.DateTime);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(361, 140);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 20);
            this.label4.TabIndex = 52;
            this.label4.Text = "Đến ngày:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(122, 140);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(69, 20);
            this.label9.TabIndex = 51;
            this.label9.Text = "Từ ngày:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(603, 142);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(94, 20);
            this.label10.TabIndex = 56;
            this.label10.Text = "Khách hàng";
            // 
            // cbokhachhang
            // 
            this.cbokhachhang.FormattingEnabled = true;
            this.cbokhachhang.Location = new System.Drawing.Point(703, 140);
            this.cbokhachhang.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbokhachhang.Name = "cbokhachhang";
            this.cbokhachhang.Size = new System.Drawing.Size(131, 28);
            this.cbokhachhang.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(34, 129);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(165, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Tổng tiền phạt trễ hạn";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tongtienphattrehan);
            this.groupBox1.Controls.Add(this.txttongthoigiantre);
            this.groupBox1.Controls.Add(this.txttongsodontrehan);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(126, 419);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(389, 226);
            this.groupBox1.TabIndex = 41;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "THÔNG TIN CHI TIẾT";
            // 
            // tongtienphattrehan
            // 
            this.tongtienphattrehan.Location = new System.Drawing.Point(210, 126);
            this.tongtienphattrehan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tongtienphattrehan.Name = "tongtienphattrehan";
            this.tongtienphattrehan.Size = new System.Drawing.Size(134, 26);
            this.tongtienphattrehan.TabIndex = 22;
            // 
            // txttongthoigiantre
            // 
            this.txttongthoigiantre.Location = new System.Drawing.Point(210, 80);
            this.txttongthoigiantre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txttongthoigiantre.Name = "txttongthoigiantre";
            this.txttongthoigiantre.Size = new System.Drawing.Size(134, 26);
            this.txttongthoigiantre.TabIndex = 20;
            // 
            // txttongsodontrehan
            // 
            this.txttongsodontrehan.Location = new System.Drawing.Point(210, 39);
            this.txttongsodontrehan.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txttongsodontrehan.Name = "txttongsodontrehan";
            this.txttongsodontrehan.Size = new System.Drawing.Size(134, 26);
            this.txttongsodontrehan.TabIndex = 19;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 20);
            this.label2.TabIndex = 17;
            this.label2.Text = "Tổng thời gian trễ";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(34, 42);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(151, 20);
            this.label11.TabIndex = 16;
            this.label11.Text = "Tổng số đơn trễ hạn";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(122, 181);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(308, 20);
            this.label6.TabIndex = 22;
            this.label6.Text = "DANH SÁCH THUÊ THIẾT BỊ CHƯA TRẢ";
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(540, 429);
            this.chart1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series2";
            this.chart1.Series.Add(series1);
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(502, 216);
            this.chart1.TabIndex = 57;
            this.chart1.Text = "chart1";
            // 
            // FrmBaocaothuechuatra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1143, 739);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cbokhachhang);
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
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FrmBaocaothuechuatra";
            this.Text = "FrmBaocaothuechuatra";
            this.Load += new System.EventHandler(this.FrmBaocaothuechuatra_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

       
        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnluu;
        private System.Windows.Forms.Button btndong;
        private System.Windows.Forms.Button btnlammoi;
        private System.Windows.Forms.Button btninra;
        private System.Windows.Forms.MaskedTextBox mskdenngay;
        private System.Windows.Forms.MaskedTextBox msktungay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cbokhachhang;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txttongthoigiantre;
        private System.Windows.Forms.TextBox txttongsodontrehan;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox tongtienphattrehan;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}
