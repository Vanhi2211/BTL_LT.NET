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
using QLChoThueThietBi;
using QLChoThueThietBi.Class;

namespace QLChoThueThietBi.FrmBaocao
{
    public partial class FrmBaocaothuedatra : Form
    {
        private int printRowIndex = 0;

        public FrmBaocaothuedatra()
        {
            InitializeComponent();
            this.Load += FrmBaocaothuedatra_Load;
        }

        private void FrmBaocaothuedatra_Load(object sender, EventArgs e)
        {
            Functions.Connect();

            cbotrangthai.DropDownStyle = ComboBoxStyle.DropDownList;
            LoadTrangThai();
            msktungay.Text = "";
            mskdenngay.Text = "";

            LoadData();
        }

        private void LoadTrangThai()
        {
            cbotrangthai.Items.Clear();
            cbotrangthai.Items.Add("Tất cả");
            cbotrangthai.Items.Add("Chưa trả");

            string sql = @"SELECT DISTINCT TrangThai
                           FROM tblThanhToan
                           WHERE TrangThai IS NOT NULL AND LTRIM(RTRIM(TrangThai)) <> N''
                           ORDER BY TrangThai";
            DataTable dt = Functions.GetDataToTable(sql);

            foreach (DataRow row in dt.Rows)
            {
                string tt = row["TrangThai"].ToString().Trim();
                if (!cbotrangthai.Items.Contains(tt))
                {
                    cbotrangthai.Items.Add(tt);
                }
            }

            cbotrangthai.SelectedIndex = 0;
        }

        private string GetTrangThaiSelectExpr()
        {
            return @"CASE 
                        WHEN bb.MaBienBanTra IS NULL THEN N'Chưa trả'
                        ELSE ISNULL(tt.TrangThai, N'Chưa thanh toán')
                     END";
        }

        private void LoadData()
        {
            try
            {
                string sql = BuildSqlQuery();

                DataTable dt = Functions.GetDataToTable(sql);
                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["MaDonDat"].HeaderText = "Mã đơn";
                    dataGridView1.Columns["TenKH"].HeaderText = "Khách hàng";
                    dataGridView1.Columns["NgayThue"].HeaderText = "Ngày thuê";
                    dataGridView1.Columns["NgayTra"].HeaderText = "Ngày trả";
                    dataGridView1.Columns["TienCoc"].HeaderText = "Tiền cọc";
                    dataGridView1.Columns["TrangThai"].HeaderText = "Trạng thái";

                    dataGridView1.Columns["NgayThue"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dataGridView1.Columns["NgayTra"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dataGridView1.Columns["TienCoc"].DefaultCellStyle.Format = "N0";

                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridView1.ReadOnly = true;
                    dataGridView1.AllowUserToAddRows = false;
                }

                VeBieuDo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string BuildSqlQuery()
        {
            string trangThaiExpr = GetTrangThaiSelectExpr();

            string sql = @"SELECT d.MaDonDat, k.TenKH, d.NgayThue, d.NgayTra, d.TienCoc,
                                  " + trangThaiExpr + @" AS TrangThai
                           FROM tblDonDatThue d
                           INNER JOIN tblKhachThue k ON d.MaKH = k.MaKH
                           LEFT JOIN tblBanGiao bg ON d.MaDonDat = bg.MaDonDat
                           LEFT JOIN tblBienBanTra bb ON bg.MaBanGiao = bb.MaBanGiao
                           LEFT JOIN tblThanhToan tt ON d.MaDonDat = tt.MaDonDat
                           WHERE 1=1";

            DateTime tuNgay, denNgay;
            if (DateTime.TryParseExact(msktungay.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tuNgay) ||
                DateTime.TryParse(msktungay.Text, out tuNgay))
            {
                sql += " AND CAST(d.NgayThue AS DATE) >= '" + tuNgay.ToString("yyyy-MM-dd") + "'";
            }
            if (DateTime.TryParseExact(mskdenngay.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out denNgay) ||
                DateTime.TryParse(mskdenngay.Text, out denNgay))
            {
                sql += " AND CAST(d.NgayThue AS DATE) <= '" + denNgay.ToString("yyyy-MM-dd") + "'";
            }

            string trangThai = cbotrangthai.Text.Trim();
            if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
            {
                sql += " AND (" + trangThaiExpr + ") = N'" + trangThai.Replace("'", "''") + "'";
            }

            sql += " ORDER BY d.NgayThue DESC";
            return sql;
        }

        private void VeBieuDo()
        {
            try
            {
                charthopdong.Series.Clear();
                charthopdong.Titles.Clear();

                Series series = new Series("Số lượng");
                series.ChartType = SeriesChartType.Pie;
                series.IsValueShownAsLabel = true;
                series.Label = "#VALX: #PERCENT{P1}";
                series.LegendText = "#VALX (#VALY)";

                string trangThaiExpr = GetTrangThaiSelectExpr();

                string sql = @"SELECT " + trangThaiExpr + @" AS TrangThai, COUNT(*) AS SoLuong
                               FROM tblDonDatThue d
                               LEFT JOIN tblBanGiao bg ON d.MaDonDat = bg.MaDonDat
                               LEFT JOIN tblBienBanTra bb ON bg.MaBanGiao = bb.MaBanGiao
                               LEFT JOIN tblThanhToan tt ON d.MaDonDat = tt.MaDonDat
                               WHERE 1=1";

                DateTime tuNgay, denNgay;
                if (DateTime.TryParseExact(msktungay.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tuNgay) ||
                    DateTime.TryParse(msktungay.Text, out tuNgay))
                {
                    sql += " AND CAST(d.NgayThue AS DATE) >= '" + tuNgay.ToString("yyyy-MM-dd") + "'";
                }
                if (DateTime.TryParseExact(mskdenngay.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out denNgay) ||
                    DateTime.TryParse(mskdenngay.Text, out denNgay))
                {
                    sql += " AND CAST(d.NgayThue AS DATE) <= '" + denNgay.ToString("yyyy-MM-dd") + "'";
                }

                string trangThai = cbotrangthai.Text.Trim();
                if (!string.IsNullOrEmpty(trangThai) && trangThai != "Tất cả")
                {
                    sql += " AND (" + trangThaiExpr + ") = N'" + trangThai.Replace("'", "''") + "'";
                }

                sql += " GROUP BY " + trangThaiExpr + " ORDER BY TrangThai";

                DataTable dt = Functions.GetDataToTable(sql);

                foreach (DataRow row in dt.Rows)
                {
                    string tenTrangThai = row["TrangThai"].ToString();
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    series.Points.AddXY(tenTrangThai, soLuong);
                }

                charthopdong.Series.Add(series);

                Title title = new Title("SỐ LƯỢNG HỢP ĐỒNG THEO TRẠNG THÁI");
                title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                charthopdong.Titles.Add(title);

                if (charthopdong.Legends.Count > 0)
                {
                    charthopdong.Legends[0].Enabled = true;
                    charthopdong.Legends[0].Docking = Docking.Right;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi vẽ biểu đồ: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            msktungay.Text = "";
            mskdenngay.Text = "";
            cbotrangthai.SelectedIndex = 0;
            LoadData();
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để lưu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "BaoCao_HopDong_TheoTrangThai_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                    {
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            sw.Write(dataGridView1.Columns[i].HeaderText);
                            if (i < dataGridView1.Columns.Count - 1) sw.Write(",");
                        }
                        sw.WriteLine();

                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                                {
                                    sw.Write(row.Cells[i].Value?.ToString().Replace(",", " "));
                                    if (i < dataGridView1.Columns.Count - 1) sw.Write(",");
                                }
                                sw.WriteLine();
                            }
                        }
                    }

                    MessageBox.Show("Lưu file thành công!\n" + sfd.FileName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lưu file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void InBaoCao()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            Font fontHeader = new Font("Arial", 9f, FontStyle.Bold);
            Font fontCell = new Font("Arial", 9f, FontStyle.Regular);

            g.DrawString("BÁO CÁO HỢP ĐỒNG THEO TRẠNG THÁI", fontTitle, Brushes.Black, left, y);
            y += 30;

            g.DrawString($"Từ ngày: {msktungay.Text}   |   Đến ngày: {mskdenngay.Text}   |   Trạng thái: {cbotrangthai.Text}", fontMeta, Brushes.Black, left, y);
            y += 28;

            string[] headers = { "Mã đơn", "Khách hàng", "Ngày thuê", "Ngày trả", "Tiền cọc", "Trạng thái" };
            int[] widths = { 110, 240, 120, 120, 140, 200 };

            int x = left;
            int rowHeight = 26;
            for (int i = 0; i < headers.Length; i++)
            {
                Rectangle rect = new Rectangle(x, y, widths[i], rowHeight);
                g.FillRectangle(Brushes.LightGray, rect);
                g.DrawRectangle(Pens.Black, rect);
                g.DrawString(headers[i], fontHeader, Brushes.Black, new RectangleF(x + 4, y + 5, widths[i] - 8, rowHeight - 6));
                x += widths[i];
            }
            y += rowHeight;

            while (printRowIndex < dataGridView1.Rows.Count)
            {
                if (y + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataGridViewRow row = dataGridView1.Rows[printRowIndex];
                if (row.IsNewRow)
                {
                    printRowIndex++;
                    continue;
                }

                object valNgayThue = row.Cells["NgayThue"].Value;
                object valNgayTra = row.Cells["NgayTra"].Value;
                object valTienCoc = row.Cells["TienCoc"].Value;

                string ngayThue = (valNgayThue != null && DateTime.TryParse(valNgayThue.ToString(), out DateTime d1)) ? d1.ToString("dd/MM/yyyy") : "";
                string ngayTra = (valNgayTra != null && DateTime.TryParse(valNgayTra.ToString(), out DateTime d2)) ? d2.ToString("dd/MM/yyyy") : "";
                decimal tienCoc = (valTienCoc != null && valTienCoc != DBNull.Value && decimal.TryParse(valTienCoc.ToString(), out decimal tc)) ? tc : 0;

                string[] values =
                {
                    row.Cells["MaDonDat"].Value?.ToString() ?? "",
                    row.Cells["TenKH"].Value?.ToString() ?? "",
                    ngayThue,
                    ngayTra,
                    tienCoc.ToString("N0"),
                    row.Cells["TrangThai"].Value?.ToString() ?? ""
                };

                x = left;
                for (int i = 0; i < values.Length; i++)
                {
                    Rectangle rect = new Rectangle(x, y, widths[i], rowHeight);
                    g.DrawRectangle(Pens.Black, rect);
                    StringFormat sf = (i == 4)
                        ? new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center }
                        : new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                    g.DrawString(values[i], fontCell, Brushes.Black, new RectangleF(x + 4, y, widths[i] - 8, rowHeight), sf);
                    x += widths[i];
                }

                y += rowHeight;
                printRowIndex++;
            }

            e.HasMorePages = false;
        }

        private void btninra_Click(object sender, EventArgs e)
        {
            InBaoCao();
        }

        private void cbotrangthai_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Chờ người dùng bấm nút Tìm kiếm (btntimkiem)
        }

        private void msktungay_Leave(object sender, EventArgs e)
        {
            // Chờ người dùng bấm nút Tìm kiếm (btntimkiem)
        }

        private void mskdenngay_Leave(object sender, EventArgs e)
        {
            // Chờ người dùng bấm nút Tìm kiếm (btntimkiem)
        }
    }
}
