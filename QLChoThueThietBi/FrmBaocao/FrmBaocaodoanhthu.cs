using QLChoThueThietBi;
using QLChoThueThietBi.Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QLChoThueThietBi.FrmBaocao
{
    public partial class FrmBaocaodoanhthu : Form
    {
        private DataTable tblDoanhThu;
        private int printRowIndex = 0;

        public FrmBaocaodoanhthu()
        {
            InitializeComponent();
            KhoiTaoForm();
        }

        private void KhoiTaoForm()
        {
            try
            {
                Functions.Connect();
                LoadComboLoaiThietBi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo kết nối/dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            textBox1.Enabled = false;
            textBox2.Enabled = false;
            textBox3.Enabled = false;

            ResetValues();
        }

        private void LoadComboLoaiThietBi()
        {
            string sql = "SELECT MaNhom, TenNhom FROM tblNhomThietBi";
            DataTable dt = Functions.GetDataToTable(sql);

            DataRow rowAll = dt.NewRow();
            rowAll["MaNhom"] = "ALL";
            rowAll["TenNhom"] = "-- Tất cả --";
            dt.Rows.InsertAt(rowAll, 0);

            comboBox1.DataSource = dt;
            comboBox1.ValueMember = "MaNhom";
            comboBox1.DisplayMember = "TenNhom";
            comboBox1.SelectedIndex = 0;
        }

        private void ResetValues()
        {
            maskedTextBox1.Text = "";
            maskedTextBox2.Text = "";
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;

            textBox1.Text = "0";
            textBox2.Text = "0";
            textBox3.Text = "0";

            dataGridView1.DataSource = null;
            tblDoanhThu = null;

            chartbaocaodoanhthu.Series.Clear();
        }

        private void btnThongke_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = DateTime.MinValue;
            DateTime denNgay = DateTime.MaxValue;
            bool coTuNgay = false;
            bool coDenNgay = false;

            string strTuNgay = maskedTextBox1.Text.Replace("/", "").Trim();
            if (!string.IsNullOrEmpty(strTuNgay))
            {
                if (!DateTime.TryParseExact(maskedTextBox1.Text.Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out tuNgay))
                {
                    MessageBox.Show("Từ ngày không đúng định dạng dd/MM/yyyy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    maskedTextBox1.Focus();
                    return;
                }
                coTuNgay = true;
            }

            string strDenNgay = maskedTextBox2.Text.Replace("/", "").Trim();
            if (!string.IsNullOrEmpty(strDenNgay))
            {
                if (!DateTime.TryParseExact(maskedTextBox2.Text.Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out denNgay))
                {
                    MessageBox.Show("Đến ngày không đúng định dạng dd/MM/yyyy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    maskedTextBox2.Focus();
                    return;
                }
                coDenNgay = true;
            }

            if (coTuNgay && coDenNgay && tuNgay > denNgay)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                maskedTextBox1.Focus();
                return;
            }

            string maNhom = (comboBox1.SelectedValue != null) ? comboBox1.SelectedValue.ToString() : "ALL";

            string sql = @"
                SELECT DISTINCT
                    tt.MaThanhToan,
                    ddt.MaDonDat,
                    kh.TenKH,
                    tt.NgayThanhToan,
                    ISNULL(tt.TongTienGoc, 0) AS TongTienGoc,
                    ISNULL(tt.TongPhuPhi, 0) AS TongPhuPhi,
                    (ISNULL(tt.TongTienGoc, 0) + ISNULL(tt.TongPhuPhi, 0)) AS TongThanhToan,
                    tt.TrangThai
                FROM tblThanhtoan tt
                INNER JOIN tblBienBanTra bbt ON tt.MaBienBanTra = bbt.MaBienBanTra
                INNER JOIN tblBanGiao bg ON bbt.MaBanGiao = bg.MaBanGiao
                INNER JOIN tblDonDatThue ddt ON bg.MaDonDat = ddt.MaDonDat
                INNER JOIN tblKhachThue kh ON ddt.MaKH = kh.MaKH
                LEFT JOIN tblChiTietThue ctt ON ddt.MaDonDat = ctt.MaDonDat
                LEFT JOIN tblThietBi tb ON ctt.MaTB = tb.MaTB
                WHERE 1 = 1 ";

            if (coTuNgay)
                sql += " AND CAST(tt.NgayThanhToan AS DATE) >= '" + tuNgay.ToString("yyyy-MM-dd") + "'";

            if (coDenNgay)
                sql += " AND CAST(tt.NgayThanhToan AS DATE) <= '" + denNgay.ToString("yyyy-MM-dd") + "'";

            if (maNhom != "ALL" && !string.IsNullOrEmpty(maNhom))
                sql += " AND tb.MaNhom = N'" + maNhom.Replace("'", "''") + "'";

            sql += " ORDER BY tt.NgayThanhToan ASC";

            try
            {
                tblDoanhThu = Functions.GetDataToTable(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dataGridView1.DataSource = tblDoanhThu;

            if (dataGridView1.Columns.Count >= 8)
            {
                dataGridView1.Columns[0].HeaderText = "Mã thanh toán";
                dataGridView1.Columns[1].HeaderText = "Mã đơn đặt";
                dataGridView1.Columns[2].HeaderText = "Khách hàng";
                dataGridView1.Columns[3].HeaderText = "Ngày thanh toán";
                dataGridView1.Columns[4].HeaderText = "Tiền gốc";
                dataGridView1.Columns[5].HeaderText = "Phụ phí";
                dataGridView1.Columns[6].HeaderText = "Tổng thanh toán";
                dataGridView1.Columns[7].HeaderText = "Trạng thái";

                dataGridView1.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns[4].DefaultCellStyle.Format = "N0";
                dataGridView1.Columns[5].DefaultCellStyle.Format = "N0";
                dataGridView1.Columns[6].DefaultCellStyle.Format = "N0";
            }

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

            decimal tongPhuPhi = 0;
            decimal tongDoanhThu = 0;
            int tongSoDon = tblDoanhThu.Rows.Count;

            foreach (DataRow row in tblDoanhThu.Rows)
            {
                tongPhuPhi += Convert.ToDecimal(row["TongPhuPhi"]);
                tongDoanhThu += Convert.ToDecimal(row["TongThanhToan"]);
            }

            textBox1.Text = tongPhuPhi.ToString("N0");
            textBox2.Text = tongDoanhThu.ToString("N0");
            textBox3.Text = tongSoDon.ToString();

            VeBieuDoDoanhThu(tblDoanhThu);

            if (tongSoDon == 0)
            {
                MessageBox.Show("Không có dữ liệu doanh thu phù hợp với điều kiện lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void VeBieuDoDoanhThu(DataTable dt)
        {
            chartbaocaodoanhthu.Series.Clear();
            Series series = new Series("Doanh thu");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "N0";

            if (dt != null && dt.Rows.Count > 0)
            {
                var nhomTheoNgay = new Dictionary<string, decimal>();
                foreach (DataRow row in dt.Rows)
                {
                    string ngayStr = DateTime.TryParse(row["NgayThanhToan"].ToString(), out DateTime d)
                        ? d.ToString("dd/MM/yyyy")
                        : row["NgayThanhToan"].ToString();

                    decimal tien = Convert.ToDecimal(row["TongThanhToan"]);
                    if (nhomTheoNgay.ContainsKey(ngayStr))
                        nhomTheoNgay[ngayStr] += tien;
                    else
                        nhomTheoNgay[ngayStr] = tien;
                }

                foreach (var item in nhomTheoNgay)
                {
                    series.Points.AddXY(item.Key, item.Value);
                }
            }

            if (chartbaocaodoanhthu.ChartAreas.Count > 0)
            {
                series.ChartArea = chartbaocaodoanhthu.ChartAreas[0].Name;
                chartbaocaodoanhthu.Series.Add(series);
                chartbaocaodoanhthu.ChartAreas[0].AxisX.Title = "Ngày thanh toán";
                chartbaocaodoanhthu.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";
                chartbaocaodoanhthu.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
            }
            else
            {
                chartbaocaodoanhthu.Series.Add(series);
            }
        }

        private void XuatBaoCaoCsv()
        {
            if (tblDoanhThu == null || tblDoanhThu.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu báo cáo để xuất! Vui lòng bấm Thống kê trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "BaoCaoDoanhThu_" + DateTime.Now.ToString("ddMMyyyy_HHmm") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                    {
                        sw.WriteLine("BÁO CÁO DOANH THU CHO THUÊ THIẾT BỊ");
                        sw.WriteLine("Từ ngày:," + maskedTextBox1.Text + ",Đến ngày:," + maskedTextBox2.Text + ",Loại thiết bị:," + comboBox1.Text);
                        sw.WriteLine("Tổng phụ phí:," + textBox1.Text.Replace(",", "") +
                                     ",Tổng doanh thu:," + textBox2.Text.Replace(",", "") +
                                     ",Tổng số đơn phát sinh doanh thu:," + textBox3.Text);
                        sw.WriteLine();
                        sw.WriteLine("Mã thanh toán,Mã đơn đặt,Khách hàng,Ngày thanh toán,Tiền gốc,Phụ phí,Tổng thanh toán,Trạng thái");

                        foreach (DataRow row in tblDoanhThu.Rows)
                        {
                            string ngay = DateTime.TryParse(row["NgayThanhToan"].ToString(), out DateTime d) ? d.ToString("dd/MM/yyyy") : "";
                            sw.WriteLine(string.Format("{0},{1},\"{2}\",{3},{4},{5},{6},\"{7}\"",
                                row["MaThanhToan"], row["MaDonDat"], row["TenKH"], ngay,
                                row["TongTienGoc"], row["TongPhuPhi"], row["TongThanhToan"], row["TrangThai"]));
                        }
                    }
                    MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InBaoCao()
        {
            if (tblDoanhThu == null || tblDoanhThu.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu báo cáo để in! Vui lòng bấm Thống kê trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            printRowIndex = 0;

            PrintDocument printDoc = new PrintDocument();
            printDoc.DefaultPageSettings.Landscape = true;
            printDoc.PrintPage += PrintBaoCao_PrintPage;

            PrintPreviewDialog preview = new PrintPreviewDialog();
            preview.Document = printDoc;
            preview.WindowState = FormWindowState.Maximized;
            preview.ShowDialog();
        }

        private void PrintBaoCao_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int left = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;

            Font fontTitle = new Font("Arial", 15, FontStyle.Bold);
            Font fontMeta = new Font("Arial", 9.5f, FontStyle.Regular);
            Font fontHeader = new Font("Arial", 8.5f, FontStyle.Bold);
            Font fontCell = new Font("Arial", 8.5f, FontStyle.Regular);

            g.DrawString("BÁO CÁO DOANH THU CHO THUÊ THIẾT BỊ", fontTitle, Brushes.Black, left, y);
            y += 30;

            g.DrawString($"Từ ngày: {maskedTextBox1.Text}   |   Đến ngày: {maskedTextBox2.Text}   |   Loại TB: {comboBox1.Text}", fontMeta, Brushes.Black, left, y);
            y += 20;

            g.DrawString($"Tổng phụ phí: {textBox1.Text} VNĐ   |   Tổng doanh thu: {textBox2.Text} VNĐ   |   Tổng số đơn: {textBox3.Text}", fontMeta, Brushes.Black, left, y);
            y += 28;

            string[] headers = { "Mã TT", "Mã đơn", "Khách hàng", "Ngày TT", "Tiền gốc", "Phụ phí", "Tổng TT", "Trạng thái" };
            int[] widths = { 90, 95, 190, 95, 105, 100, 115, 110 };

            int x = left;
            int rowHeight = 24;
            for (int i = 0; i < headers.Length; i++)
            {
                Rectangle rect = new Rectangle(x, y, widths[i], rowHeight);
                g.FillRectangle(Brushes.LightGray, rect);
                g.DrawRectangle(Pens.Black, rect);
                g.DrawString(headers[i], fontHeader, Brushes.Black, new RectangleF(x + 3, y + 4, widths[i] - 6, rowHeight - 4));
                x += widths[i];
            }
            y += rowHeight;

            while (printRowIndex < tblDoanhThu.Rows.Count)
            {
                if (y + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataRow row = tblDoanhThu.Rows[printRowIndex];
                string ngay = DateTime.TryParse(row["NgayThanhToan"].ToString(), out DateTime d) ? d.ToString("dd/MM/yyyy") : "";
                decimal tienGoc = row["TongTienGoc"] != DBNull.Value ? Convert.ToDecimal(row["TongTienGoc"]) : 0;
                decimal phuPhi = row["TongPhuPhi"] != DBNull.Value ? Convert.ToDecimal(row["TongPhuPhi"]) : 0;
                decimal tongTT = row["TongThanhToan"] != DBNull.Value ? Convert.ToDecimal(row["TongThanhToan"]) : 0;

                string[] values =
                {
                    row["MaThanhToan"].ToString(),
                    row["MaDonDat"].ToString(),
                    row["TenKH"].ToString(),
                    ngay,
                    tienGoc.ToString("N0"),
                    phuPhi.ToString("N0"),
                    tongTT.ToString("N0"),
                    row["TrangThai"].ToString()
                };

                x = left;
                for (int i = 0; i < values.Length; i++)
                {
                    Rectangle rect = new Rectangle(x, y, widths[i], rowHeight);
                    g.DrawRectangle(Pens.Black, rect);
                    StringFormat sf = (i >= 4 && i <= 6)
                        ? new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center }
                        : new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                    g.DrawString(values[i], fontCell, Brushes.Black, new RectangleF(x + 3, y, widths[i] - 6, rowHeight), sf);
                    x += widths[i];
                }

                y += rowHeight;
                printRowIndex++;
            }

            e.HasMorePages = false;
        }

        private void btnInra_Click(object sender, EventArgs e)
        {
            InBaoCao();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            ResetValues();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            XuatBaoCaoCsv();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmBaocaodoanhthu_Load(object sender, EventArgs e)
        {
            btnThongke_Click(sender, e);
        }
    }
}
