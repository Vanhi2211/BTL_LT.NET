namespace QLChoThueThietBi.FrmBaocao
{
    partial class Frmtop5thietbithuenhieunhat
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.btndong = new System.Windows.Forms.Button();
            this.btnlammoi = new System.Windows.Forms.Button();
            this.btninra = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txttongsoluotthue = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cboloaithietbi = new System.Windows.Forms.ComboBox();
            this.mskdenngay = new System.Windows.Forms.MaskedTextBox();
            this.msktungay = new System.Windows.Forms.MaskedTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnluu = new System.Windows.Forms.Button();
            this.charttop5 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.charttop5)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(144, 272);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(885, 152);
            this.dataGridView1.TabIndex = 50;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.SkyBlue;
            this.label8.Location = new System.Drawing.Point(240, 48);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(668, 48);
            this.label8.TabIndex = 49;
            this.label8.Text = "TOP THIẾT BỊ CHO THUÊ NHIỀU NHẤT";
            // 
            // btndong
            // 
            this.btndong.BackColor = System.Drawing.Color.SkyBlue;
            this.btndong.Location = new System.Drawing.Point(889, 710);
            this.btndong.Name = "btndong";
            this.btndong.Size = new System.Drawing.Size(140, 54);
            this.btndong.TabIndex = 47;
            this.btndong.Text = "Đóng";
            this.btndong.UseVisualStyleBackColor = false;
            // 
            // btnlammoi
            // 
            this.btnlammoi.BackColor = System.Drawing.Color.SkyBlue;
            this.btnlammoi.Location = new System.Drawing.Point(633, 711);
            this.btnlammoi.Name = "btnlammoi";
            this.btnlammoi.Size = new System.Drawing.Size(147, 54);
            this.btnlammoi.TabIndex = 46;
            this.btnlammoi.Text = "Làm mới ";
            this.btnlammoi.UseVisualStyleBackColor = false;
            // 
            // btninra
            // 
            this.btninra.BackColor = System.Drawing.Color.SkyBlue;
            this.btninra.Location = new System.Drawing.Point(380, 711);
            this.btninra.Name = "btninra";
            this.btninra.Size = new System.Drawing.Size(143, 54);
            this.btninra.TabIndex = 45;
            this.btninra.Text = "In ra";
            this.btninra.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(140, 249);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(129, 20);
            this.label6.TabIndex = 42;
            this.label6.Text = "Xếp hạng thiết bị";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txttongsoluotthue);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cboloaithietbi);
            this.groupBox1.Controls.Add(this.mskdenngay);
            this.groupBox1.Controls.Add(this.msktungay);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(140, 112);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(889, 134);
            this.groupBox1.TabIndex = 41;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Thông tin chi tiết ";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txttongsoluotthue
            // 
            this.txttongsoluotthue.Location = new System.Drawing.Point(186, 91);
            this.txttongsoluotthue.Name = "txttongsoluotthue";
            this.txttongsoluotthue.Size = new System.Drawing.Size(69, 26);
            this.txttongsoluotthue.TabIndex = 51;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(48, 94);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(132, 20);
            this.label7.TabIndex = 52;
            this.label7.Text = "Tổng số lượt thuê";
            // 
            // cboloaithietbi
            // 
            this.cboloaithietbi.FormattingEnabled = true;
            this.cboloaithietbi.Location = new System.Drawing.Point(696, 47);
            this.cboloaithietbi.Name = "cboloaithietbi";
            this.cboloaithietbi.Size = new System.Drawing.Size(131, 28);
            this.cboloaithietbi.TabIndex = 7;
            // 
            // mskdenngay
            // 
            this.mskdenngay.Location = new System.Drawing.Point(417, 44);
            this.mskdenngay.Mask = "00/00/0000";
            this.mskdenngay.Name = "mskdenngay";
            this.mskdenngay.Size = new System.Drawing.Size(131, 26);
            this.mskdenngay.TabIndex = 6;
            this.mskdenngay.ValidatingType = typeof(System.DateTime);
            // 
            // msktungay
            // 
            this.msktungay.Location = new System.Drawing.Point(156, 41);
            this.msktungay.Mask = "00/00/0000";
            this.msktungay.Name = "msktungay";
            this.msktungay.Size = new System.Drawing.Size(131, 26);
            this.msktungay.TabIndex = 5;
            this.msktungay.ValidatingType = typeof(System.DateTime);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(596, 50);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Loại thiết bị:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(321, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Đến ngày:";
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
            // btnluu
            // 
            this.btnluu.BackColor = System.Drawing.Color.SkyBlue;
            this.btnluu.Location = new System.Drawing.Point(144, 710);
            this.btnluu.Name = "btnluu";
            this.btnluu.Size = new System.Drawing.Size(136, 54);
            this.btnluu.TabIndex = 44;
            this.btnluu.Text = "Lưu";
            this.btnluu.UseVisualStyleBackColor = false;
            // 
            // charttop5
            // 
            chartArea1.Name = "ChartArea1";
            this.charttop5.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.charttop5.Legends.Add(legend1);
            this.charttop5.Location = new System.Drawing.Point(144, 430);
            this.charttop5.Name = "charttop5";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.charttop5.Series.Add(series1);
            this.charttop5.Size = new System.Drawing.Size(885, 256);
            this.charttop5.TabIndex = 51;
            this.charttop5.Text = "chart1";
            // 
            // Frmtop5thietbithuenhieunhat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1169, 777);
            this.Controls.Add(this.charttop5);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btndong);
            this.Controls.Add(this.btnlammoi);
            this.Controls.Add(this.btninra);
            this.Controls.Add(this.btnluu);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox1);
            this.Name = "Frmtop5thietbithuenhieunhat";
            this.Text = "Frmtop5thietbithuenhieunhat";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.charttop5)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btndong;
        private System.Windows.Forms.Button btnlammoi;
        private System.Windows.Forms.Button btninra;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox cboloaithietbi;
        private System.Windows.Forms.MaskedTextBox mskdenngay;
        private System.Windows.Forms.MaskedTextBox msktungay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txttongsoluotthue;
        private System.Windows.Forms.Button btnluu;
        private System.Windows.Forms.DataVisualization.Charting.Chart charttop5;
    }
}