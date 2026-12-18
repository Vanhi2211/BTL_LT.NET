using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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

        private string EscapeXml(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&apos;");
        }

        private string FormatCellDate(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            return DateTime.TryParse(value.ToString(), out DateTime d) ? d.ToString("dd/MM/yyyy") : value.ToString();
        }

        private void XuatBaoCaoExcel()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook (*.xls)|*.xls";
            sfd.FileName = "BaoCao_HopDong_TheoTrangThai_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xls";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("<?xml version=\"1.0\"?>");
                    sb.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
                    sb.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");
                    sb.AppendLine("<Worksheet ss:Name=\"BaoCaoHopDong\"><Table>");

                    sb.AppendLine("<Row><Cell><Data ss:Type=\"String\">BÁO CÁO HỢP ĐỒNG THEO TRẠNG THÁI</Data></Cell></Row>");
                    sb.AppendLine("<Row>" +
                        "<Cell><Data ss:Type=\"String\">Từ ngày</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(msktungay.Text) + "</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Đến ngày</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(mskdenngay.Text) + "</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Trạng thái</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(cbotrangthai.Text) + "</Data></Cell>" +
                        "</Row>");
                    sb.AppendLine("<Row />");

                    sb.Append("<Row>");
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                    {
                        sb.Append("<Cell><Data ss:Type=\"String\">" + EscapeXml(col.HeaderText) + "</Data></Cell>");
                    }
                    sb.AppendLine("</Row>");

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;

                        sb.Append("<Row>");
                        for (int i = 0; i < dataGridView1.Columns.Count; i++)
                        {
                            string colName = dataGridView1.Columns[i].Name;
                            object val = row.Cells[i].Value;

                            if (colName == "NgayThue" || colName == "NgayTra")
                            {
                                sb.Append("<Cell><Data ss:Type=\"String\">" + EscapeXml(FormatCellDate(val)) + "</Data></Cell>");
                            }
                            else if (colName == "TienCoc" && val != null && val != DBNull.Value &&
                                     decimal.TryParse(val.ToString(), out decimal tienCoc))
                            {
                                sb.Append("<Cell><Data ss:Type=\"Number\">" + tienCoc.ToString(CultureInfo.InvariantCulture) + "</Data></Cell>");
                            }
                            else
                            {
                                sb.Append("<Cell><Data ss:Type=\"String\">" + EscapeXml(val?.ToString() ?? "") + "</Data></Cell>");
                            }
                        }
                        sb.AppendLine("</Row>");
                    }

                    sb.AppendLine("</Table></Worksheet></Workbook>");
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Xuất file Excel thành công!\n" + sfd.FileName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btninra_Click(object sender, EventArgs e)
        {
            XuatBaoCaoExcel();
        }

        private void cbotrangthai_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbotrangthai.SelectedIndex >= 0)
                LoadData();
        }

        private void msktungay_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(msktungay.Text) && msktungay.Text != "  /  /")
                LoadData();
        }

        private void mskdenngay_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(mskdenngay.Text) && mskdenngay.Text != "  /  /")
                LoadData();
        }
    }
}
