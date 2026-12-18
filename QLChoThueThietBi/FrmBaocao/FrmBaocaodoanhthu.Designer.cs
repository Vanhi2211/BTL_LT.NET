using System;

namespace QLChoThueThietBi.FrmBaocao
{
    partial class FrmBaocaodoanhthu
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txttongsodonphatsinhdt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cboloaithietbi = new System.Windows.Forms.ComboBox();
            this.mskdenngay = new System.Windows.Forms.MaskedTextBox();
            this.msktungay = new System.Windows.Forms.MaskedTextBox();
            this.txttongphuphi = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txttongdoanhthu = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnthongke = new System.Windows.Forms.Button();
            this.btninra = new System.Windows.Forms.Button();
            this.btnlammoi = new System.Windows.Forms.Button();
            this.btndong = new System.Windows.Forms.Button();
            this.btnluu = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.chartdoanhthu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartdoanhthu)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txttongsodonphatsinhdt);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cboloaithietbi);
            this.groupBox1.Controls.Add(this.mskdenngay);
            this.groupBox1.Controls.Add(this.msktungay);
            this.groupBox1.Controls.Add(this.txttongphuphi);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txttongdoanhthu);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(117, 111);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(889, 157);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin lọc báo cáo doanh thu";
            // 
            // txttongsodonphatsinhdt
            // 
            this.txttongsodonphatsinhdt.Location = new System.Drawing.Point(670, 81);
            this.txttongsodonphatsinhdt.Name = "txttongsodonphatsinhdt";
            this.txttongsodonphatsinhdt.Size = new System.Drawing.Size(70, 26);
            this.txttongsodonphatsinhdt.TabIndex = 21;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(422, 87);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(242, 20);
            this.label4.TabIndex = 20;
            this.label4.Text = "Tổng số đơn phát sinh doanh thu";
            // 
            // cboloaithietbi
            // 
            this.cboloaithietbi.FormattingEnabled = true;
            this.cboloaithietbi.Location = new System.Drawing.Point(669, 39);
            this.cboloaithietbi.Name = "cboloaithietbi";
            this.cboloaithietbi.Size = new System.Drawing.Size(131, 28);
            this.cboloaithietbi.TabIndex = 7;
            // 
            // mskdenngay
            // 
            this.mskdenngay.Location = new System.Drawing.Point(396, 41);
            this.mskdenngay.Mask = "00/00/0000";
            this.mskdenngay.Name = "mskdenngay";
            this.mskdenngay.Size = new System.Drawing.Size(131, 26);
            this.mskdenngay.TabIndex = 6;
            this.mskdenngay.ValidatingType = typeof(System.DateTime);
            // 
            // msktungay
            // 
            this.msktungay.Location = new System.Drawing.Point(146, 41);
            this.msktungay.Mask = "00/00/0000";
            this.msktungay.Name = "msktungay";
            this.msktungay.Size = new System.Drawing.Size(131, 26);
            this.msktungay.TabIndex = 5;
            this.msktungay.ValidatingType = typeof(System.DateTime);
            // 
            // txttongphuphi
            // 
            this.txttongphuphi.Location = new System.Drawing.Point(194, 84);
            this.txttongphuphi.Name = "txttongphuphi";
            this.txttongphuphi.Size = new System.Drawing.Size(178, 26);
            this.txttongphuphi.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(48, 90);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 20);
            this.label5.TabIndex = 3;
            this.label5.Text = "Tổng phụ phí:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(573, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(90, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Loại thiết bị";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(309, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Đến ngày:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(48, 122);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 20);
            this.label7.TabIndex = 19;
            this.label7.Text = "Tổng doanh thu:";
            // 
            // txttongdoanhthu
            // 
            this.txttongdoanhthu.Location = new System.Drawing.Point(194, 122);
            this.txttongdoanhthu.Name = "txttongdoanhthu";
            this.txttongdoanhthu.Size = new System.Drawing.Size(178, 26);
            this.txttongdoanhthu.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(48, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Từ ngày:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(117, 281);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 20);
            this.label6.TabIndex = 18;
            this.label6.Text = "Chi tiết doanh thu";
            // 
            // btnthongke
            // 
            this.btnthongke.BackColor = System.Drawing.Color.SkyBlue;
            this.btnthongke.Location = new System.Drawing.Point(121, 687);
            this.btnthongke.Name = "btnthongke";
            this.btnthongke.Size = new System.Drawing.Size(83, 54);
            this.btnthongke.TabIndex = 32;
            this.btnthongke.Text = "Thống kê";
            this.btnthongke.UseVisualStyleBackColor = false;
            this.btnthongke.Click += new System.EventHandler(this.btnthongke_Click);
            // 
            // btninra
            // 
            this.btninra.BackColor = System.Drawing.Color.SkyBlue;
            this.btninra.Location = new System.Drawing.Point(324, 687);
            this.btninra.Name = "btninra";
            this.btninra.Size = new System.Drawing.Size(83, 54);
            this.btninra.TabIndex = 33;
            this.btninra.Text = "In ra";
            this.btninra.UseVisualStyleBackColor = false;
            this.btninra.Click += new System.EventHandler(this.btninra_Click);
            // 
            // btnlammoi
            // 
            this.btnlammoi.BackColor = System.Drawing.Color.SkyBlue;
            this.btnlammoi.Location = new System.Drawing.Point(527, 687);
            this.btnlammoi.Name = "btnlammoi";
            this.btnlammoi.Size = new System.Drawing.Size(83, 54);
            this.btnlammoi.TabIndex = 35;
            this.btnlammoi.Text = "Làm mới ";
            this.btnlammoi.UseVisualStyleBackColor = false;
            this.btnlammoi.Click += new System.EventHandler(this.btnlammoi_Click);
            // 
            // btndong
            // 
            this.btndong.BackColor = System.Drawing.Color.SkyBlue;
            this.btndong.Location = new System.Drawing.Point(923, 687);
            this.btndong.Name = "btndong";
            this.btndong.Size = new System.Drawing.Size(83, 54);
            this.btndong.TabIndex = 36;
            this.btndong.Text = "Đóng";
            this.btndong.UseVisualStyleBackColor = false;
            this.btndong.Click += new System.EventHandler(this.btndong_Click);
            // 
            // btnluu
            // 
            this.btnluu.BackColor = System.Drawing.Color.SkyBlue;
            this.btnluu.Location = new System.Drawing.Point(726, 687);
            this.btnluu.Name = "btnluu";
            this.btnluu.Size = new System.Drawing.Size(83, 54);
            this.btnluu.TabIndex = 37;
            this.btnluu.Text = "Lưu";
            this.btnluu.UseVisualStyleBackColor = false;
            this.btnluu.Click += new System.EventHandler(this.btnluu_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.SkyBlue;
            this.label8.Location = new System.Drawing.Point(342, 46);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(408, 48);
            this.label8.TabIndex = 38;
            this.label8.Text = "BÁO CÁO DOANH THU";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(121, 314);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(885, 131);
            this.dataGridView1.TabIndex = 39;
            // 
            // chartdoanhthu
            // 
            chartArea1.Name = "ChartArea1";
            this.chartdoanhthu.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartdoanhthu.Legends.Add(legend1);
            this.chartdoanhthu.Location = new System.Drawing.Point(121, 451);
            this.chartdoanhthu.Name = "chartdoanhthu";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartdoanhthu.Series.Add(series1);
            this.chartdoanhthu.Size = new System.Drawing.Size(878, 216);
            this.chartdoanhthu.TabIndex = 40;
            this.chartdoanhthu.Text = "chart1";
            // 
            // FrmBaocaodoanhthu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1129, 778);
            this.Controls.Add(this.chartdoanhthu);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnluu);
            this.Controls.Add(this.btndong);
            this.Controls.Add(this.btnlammoi);
            this.Controls.Add(this.btninra);
            this.Controls.Add(this.btnthongke);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox1);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "FrmBaocaodoanhthu";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartdoanhthu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void label2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox msktungay;
        private System.Windows.Forms.TextBox txttongphuphi;
        private System.Windows.Forms.TextBox txttongdoanhthu;
        private System.Windows.Forms.ComboBox cboloaithietbi;
        private System.Windows.Forms.MaskedTextBox mskdenngay;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnthongke;
        private System.Windows.Forms.Button btninra;
        private System.Windows.Forms.Button btnlammoi;
        private System.Windows.Forms.Button btndong;
        private System.Windows.Forms.Button btnluu;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txttongsodonphatsinhdt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartdoanhthu;
    }
}