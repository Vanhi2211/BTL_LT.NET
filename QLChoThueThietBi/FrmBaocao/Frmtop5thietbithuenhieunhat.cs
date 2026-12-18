using QLChoThueThietBi;
using QLChoThueThietBi.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QLChoThueThietBi.FrmBaocao
{
    public partial class Frmtop5thietbithuenhieunhat : Form
    {
        private DataTable tblTop5;
        private bool isLoading = false;

        public Frmtop5thietbithuenhieunhat()
        {
            InitializeComponent();
            this.Load += Frmtop5thietbithuenhieunhat_Load;
        }

        private void Frmtop5thietbithuenhieunhat_Load(object sender, EventArgs e)
        {
            isLoading = true;
            try
            {
                Functions.Connect();
                txttongsoluotthue.Enabled = false;
                cboloaithietbi.DropDownStyle = ComboBoxStyle.DropDownList;

                LoadComboLoaiThietBi();

                cboloaithietbi.SelectedIndexChanged += cboloaithietbi_SelectedIndexChanged;
                msktungay.Leave += msktungay_Leave;
                mskdenngay.Leave += mskdenngay_Leave;
                btnlammoi.Click += btnlammoi_Click;
                btninra.Click += btninra_Click;
                btnluu.Click += btnluu_Click;
                btndong.Click += btndong_Click;

                ResetValues();
            }
            finally
            {
                isLoading = false;
            }

            Load_DataGridView();
        }

        private void LoadComboLoaiThietBi()
        {
            cboloaithietbi.Items.Clear();
            cboloaithietbi.Items.Add("Tất cả");

            string sql = "SELECT DISTINCT TenNhom FROM tblNhomThietBi WHERE TenNhom IS NOT NULL ORDER BY TenNhom";
            DataTable dt = Functions.GetDataToTable(sql);

            foreach (DataRow row in dt.Rows)
            {
                string tenNhom = row["TenNhom"].ToString().Trim();
                if (!string.IsNullOrEmpty(tenNhom) && !cboloaithietbi.Items.Contains(tenNhom))
                {
                    cboloaithietbi.Items.Add(tenNhom);
                }
            }

            cboloaithietbi.SelectedIndex = 0;
        }

        private void ResetValues()
        {
            msktungay.Text = "";
            mskdenngay.Text = "";
            if (cboloaithietbi.Items.Count > 0)
                cboloaithietbi.SelectedIndex = 0;

            txttongsoluotthue.Text = "0";
            dataGridView1.DataSource = null;
            tblTop5 = null;
            charttop5.Series.Clear();
            charttop5.Titles.Clear();
        }

        private bool TryParseNgay(MaskedTextBox msk, out DateTime ngay)
        {
            ngay = DateTime.MinValue;
            msk.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            string raw = msk.Text.Trim();
            msk.TextMaskFormat = MaskFormat.IncludePromptAndLiterals;

            if (string.IsNullOrEmpty(raw))
                return false;

            return DateTime.TryParseExact(msk.Text.Trim(), "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngay);
        }

        private string BuildFilterSql()
        {
            string filter = " WHERE 1=1";

            if (TryParseNgay(msktungay, out DateTime tuNgay))
                filter += " AND CAST(ddt.NgayThue AS DATE) >= '" + tuNgay.ToString("yyyy-MM-dd") + "'";

            if (TryParseNgay(mskdenngay, out DateTime denNgay))
                filter += " AND CAST(ddt.NgayThue AS DATE) <= '" + denNgay.ToString("yyyy-MM-dd") + "'";

            if (cboloaithietbi.SelectedIndex > 0 && cboloaithietbi.SelectedItem != null && !(cboloaithietbi.SelectedItem is DataRowView))
            {
                string tenNhom = cboloaithietbi.SelectedItem.ToString().Trim();
                filter += " AND ntb.TenNhom = N'" + tenNhom.Replace("'", "''") + "'";
            }

            return filter;
        }

        private void Load_DataGridView()
        {
            try
            {
                string filter = BuildFilterSql();

                string sql = "SELECT TOP 5 tb.MaTB, tb.TenTB, ISNULL(ntb.TenNhom, N'') AS TenNhom, " +
                             "COUNT(DISTINCT ctt.MaDonDat) AS SoLuotThue, " +
                             "COUNT(ctt.MaTB) AS TongSoLuongThue " +
                             "FROM tblChiTietThue ctt " +
                             "INNER JOIN tblDonDatThue ddt ON ctt.MaDonDat = ddt.MaDonDat " +
                             "INNER JOIN tblThietBi tb ON ctt.MaTB = tb.MaTB " +
                             "LEFT JOIN tblNhomThietBi ntb ON tb.MaNhom = ntb.MaNhom" +
                             filter + " " +
                             "GROUP BY tb.MaTB, tb.TenTB, ntb.TenNhom " +
                             "ORDER BY SoLuotThue DESC, TongSoLuongThue DESC, tb.TenTB ASC";

                tblTop5 = Functions.GetDataToTable(sql);
                dataGridView1.DataSource = tblTop5;

                string sqlTong = "SELECT ISNULL(COUNT(DISTINCT ctt.MaDonDat), 0) AS TongLuot " +
                                 "FROM tblChiTietThue ctt " +
                                 "INNER JOIN tblDonDatThue ddt ON ctt.MaDonDat = ddt.MaDonDat " +
                                 "INNER JOIN tblThietBi tb ON ctt.MaTB = tb.MaTB " +
                                 "LEFT JOIN tblNhomThietBi ntb ON tb.MaNhom = ntb.MaNhom" +
                                 filter;

                DataTable dtTong = Functions.GetDataToTable(sqlTong);
                int tongLuot = (dtTong != null && dtTong.Rows.Count > 0 && dtTong.Rows[0]["TongLuot"] != DBNull.Value)
                    ? Convert.ToInt32(dtTong.Rows[0]["TongLuot"])
                    : 0;
                txttongsoluotthue.Text = tongLuot.ToString("N0");

                if (dataGridView1.Columns.Count >= 5)
                {
                    dataGridView1.Columns[0].HeaderText = "Mã thiết bị";
                    dataGridView1.Columns[1].HeaderText = "Tên thiết bị";
                    dataGridView1.Columns[2].HeaderText = "Loại thiết bị";
                    dataGridView1.Columns[3].HeaderText = "Số lượt thuê";
                    dataGridView1.Columns[4].HeaderText = "Tổng số lượng";

                    dataGridView1.Columns[3].DefaultCellStyle.Format = "N0";
                    dataGridView1.Columns[4].DefaultCellStyle.Format = "N0";
                }

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

                VeBieuDo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VeBieuDo()
        {
            try
            {
                charttop5.Series.Clear();
                charttop5.Titles.Clear();

                Series series = new Series("Số lượt thuê");
                series.ChartType = SeriesChartType.Column;
                series.IsValueShownAsLabel = true;
                series.Label = "#VALY";
                series.LegendText = "#VALX";

                if (tblTop5 != null)
                {
                    foreach (DataRow row in tblTop5.Rows)
                    {
                        string tenTB = row["TenTB"].ToString();
                        int soLuot = row["SoLuotThue"] == DBNull.Value ? 0 : Convert.ToInt32(row["SoLuotThue"]);
                        series.Points.AddXY(tenTB, soLuot);
                    }
                }

                charttop5.Series.Add(series);

                Title title = new Title("TOP 5 THIẾT BỊ CHO THUÊ NHIỀU NHẤT");
                title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                charttop5.Titles.Add(title);

                if (charttop5.Legends.Count > 0)
                {
                    charttop5.Legends[0].Enabled = true;
                    charttop5.Legends[0].Docking = Docking.Right;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi vẽ biểu đồ: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            isLoading = true;
            try
            {
                ResetValues();
            }
            finally
            {
                isLoading = false;
            }

            Load_DataGridView();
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
            sfd.FileName = "BaoCao_Top5_ThietBi_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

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

        private void XuatBaoCaoExcel()
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook (*.xls)|*.xls";
            sfd.FileName = "BaoCao_Top5_ThietBi_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xls";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("<?xml version=\"1.0\"?>");
                    sb.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
                    sb.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");
                    sb.AppendLine("<Worksheet ss:Name=\"Top5ThietBi\"><Table>");

                    sb.AppendLine("<Row><Cell><Data ss:Type=\"String\">TOP 5 THIẾT BỊ CHO THUÊ NHIỀU NHẤT</Data></Cell></Row>");
                    sb.AppendLine("<Row>" +
                        "<Cell><Data ss:Type=\"String\">Từ ngày</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(msktungay.Text) + "</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Đến ngày</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(mskdenngay.Text) + "</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Loại thiết bị</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(cboloaithietbi.Text) + "</Data></Cell>" +
                        "</Row>");
                    sb.AppendLine("<Row>" +
                        "<Cell><Data ss:Type=\"String\">Tổng số lượt thuê</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(txttongsoluotthue.Text) + "</Data></Cell>" +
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
                            object val = row.Cells[i].Value;
                            if ((i == 3 || i == 4) && val != null && val != DBNull.Value &&
                                decimal.TryParse(val.ToString(), out decimal soLuong))
                            {
                                sb.Append("<Cell><Data ss:Type=\"Number\">" + soLuong.ToString(CultureInfo.InvariantCulture) + "</Data></Cell>");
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

        private void cboloaithietbi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (cboloaithietbi.SelectedIndex >= 0)
                Load_DataGridView();
        }

        private void msktungay_Leave(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (TryParseNgay(msktungay, out _))
                Load_DataGridView();
        }

        private void mskdenngay_Leave(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (TryParseNgay(mskdenngay, out _))
                Load_DataGridView();
        }
        private void groupBox1_Enter(object sender, EventArgs e) { }
    }
}
