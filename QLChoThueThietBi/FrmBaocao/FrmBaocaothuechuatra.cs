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
using QLChoThueThietBi;
using System.Windows.Forms.DataVisualization.Charting;
using QLChoThueThietBi.Class;

namespace QLChoThueThietBi.FrmBaocao
{
    public partial class FrmBaocaothuechuatra : Form
    {
        DataTable tblThueTreHan;
        private bool isLoading = false;

        public FrmBaocaothuechuatra()
        {
            InitializeComponent();
        }

        private void FrmBaocaothuechuatra_Load(object sender, EventArgs e)
        {
            isLoading = true;
            try
            {
                Functions.Connect();

                LoadComboKhachHang();
                cbokhachhang.SelectedIndexChanged -= cbokhachhang_SelectedIndexChanged;
                cbokhachhang.SelectedIndexChanged += cbokhachhang_SelectedIndexChanged;

                txttongsodontrehan.Enabled = false;
                txttongthoigiantre.Enabled = false;
                tongtienphattrehan.Enabled = false;

                ResetValues();
                Load_DataGridView();
            }
            finally
            {
                isLoading = false;
            }
        }

        private void cbokhachhang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            Load_DataGridView();
        }

        private void LoadComboKhachHang()
        {
            string sql = "SELECT MaKH, TenKH FROM tblKhachThue ORDER BY TenKH";
            Functions.FillCombo(sql, cbokhachhang, "MaKH", "TenKH");

            if (cbokhachhang.DataSource is DataTable dt)
            {
                DataRow allRow = dt.NewRow();
                allRow["MaKH"] = "";
                allRow["TenKH"] = "Tất cả";
                dt.Rows.InsertAt(allRow, 0);
                cbokhachhang.DataSource = dt;
            }
            else
            {
                cbokhachhang.Items.Insert(0, "Tất cả");
            }

            cbokhachhang.SelectedIndex = 0;
        }

        private void ResetValues()
        {
            msktungay.Text = "";
            mskdenngay.Text = "";
            if (cbokhachhang.Items.Count > 0)
                cbokhachhang.SelectedIndex = 0;
            else
                cbokhachhang.SelectedIndex = -1;
            txttongsodontrehan.Text = "0";
            txttongthoigiantre.Text = "0";
            tongtienphattrehan.Text = "0";
            dataGridView1.DataSource = null;
            tblThueTreHan = null;
            chart1.Series.Clear();
        }

        private void Load_DataGridView()
        {
            string sql = "SELECT DISTINCT dt.MaDonDat, kh.TenKH, tb.TenTB, ct.GiaThietBi, " +
                         "dt.NgayThue, dt.NgayTra, bbt.NgayTraThucTe, " +
                         "CASE WHEN DATEDIFF(DAY, dt.NgayTra, GETDATE()) > 0 " +
                         "THEN DATEDIFF(DAY, dt.NgayTra, GETDATE()) ELSE 0 END AS SoNgayTre, " +
                         "ISNULL(bbt.PhiTraTre, 0) AS PhiTraTre, " +
                         "CASE WHEN bbt.NgayTraThucTe IS NULL THEN N'Chưa trả' ELSE bbt.TinhTrang END AS TrangThai " +
                         "FROM tblDonDatThue dt " +
                         "INNER JOIN tblKhachThue kh ON dt.MaKH = kh.MaKH " +
                         "LEFT JOIN tblChiTietThue ct ON dt.MaDonDat = ct.MaDonDat " +
                         "LEFT JOIN tblThietBi tb ON ct.MaTB = tb.MaTB " +
                         "LEFT JOIN tblBanGiao bg ON dt.MaDonDat = bg.MaDonDat " +
                         "LEFT JOIN tblBienBanTra bbt ON bg.MaBanGiao = bbt.MaBanGiao " +
                         "WHERE (((bbt.MaBienBanTra IS NULL OR bbt.NgayTraThucTe IS NULL) AND dt.NgayTra < GETDATE()) " +
                         "OR (bbt.NgayTraThucTe IS NOT NULL AND bbt.NgayTraThucTe > dt.NgayTra))";

            string tuNgayStr = msktungay.Text.Replace("/", "").Trim();
            if (!string.IsNullOrEmpty(tuNgayStr))
            {
                if (!DateTime.TryParseExact(msktungay.Text.Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime tuNgay))
                {
                    MessageBox.Show("Từ ngày không đúng định dạng dd/MM/yyyy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    msktungay.Focus();
                    return;
                }
                sql += " AND dt.NgayTra >= '" + tuNgay.ToString("yyyy-MM-dd") + "'";
            }

            string denNgayStr = mskdenngay.Text.Replace("/", "").Trim();
            if (!string.IsNullOrEmpty(denNgayStr))
            {
                if (!DateTime.TryParseExact(mskdenngay.Text.Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime denNgay))
                {
                    MessageBox.Show("Đến ngày không đúng định dạng dd/MM/yyyy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    mskdenngay.Focus();
                    return;
                }
                sql += " AND dt.NgayTra <= '" + denNgay.ToString("yyyy-MM-dd") + "'";
            }

            if (cbokhachhang.SelectedIndex > 0 && cbokhachhang.SelectedValue != null && !(cbokhachhang.SelectedValue is DataRowView))
            {
                string maKH = cbokhachhang.SelectedValue.ToString().Trim().Replace("'", "''");
                if (!string.IsNullOrEmpty(maKH))
                    sql += " AND dt.MaKH = N'" + maKH + "'";
            }

            tblThueTreHan = Functions.GetDataToTable(sql);
            dataGridView1.DataSource = tblThueTreHan;

            if (dataGridView1.Columns.Count >= 10)
            {
                dataGridView1.Columns[0].HeaderText = "Mã đơn đặt";
                dataGridView1.Columns[1].HeaderText = "Khách hàng";
                dataGridView1.Columns[2].HeaderText = "Tên thiết bị";
                dataGridView1.Columns[3].HeaderText = "Giá thiết bị";
                dataGridView1.Columns[4].HeaderText = "Ngày thuê";
                dataGridView1.Columns[5].HeaderText = "Hạn trả";
                dataGridView1.Columns[6].HeaderText = "Ngày trả thực tế";
                dataGridView1.Columns[7].HeaderText = "Số ngày trễ";
                dataGridView1.Columns[8].HeaderText = "Phí trả trễ";
                dataGridView1.Columns[9].HeaderText = "Trạng thái";

                dataGridView1.Columns[3].DefaultCellStyle.Format = "N0";
                dataGridView1.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns[5].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns[6].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns[8].DefaultCellStyle.Format = "N0";
            }

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

            HashSet<string> dsDon = new HashSet<string>();
            int tongNgayTre = 0;
            decimal tongTienPhat = 0;

            foreach (DataRow row in tblThueTreHan.Rows)
            {
                string maDon = row["MaDonDat"].ToString();
                if (!string.IsNullOrEmpty(maDon))
                    dsDon.Add(maDon);

                if (row["SoNgayTre"] != DBNull.Value)
                    tongNgayTre += Convert.ToInt32(row["SoNgayTre"]);

                if (row["PhiTraTre"] != DBNull.Value)
                    tongTienPhat += Convert.ToDecimal(row["PhiTraTre"]);
            }

            txttongsodontrehan.Text = dsDon.Count.ToString();
            txttongthoigiantre.Text = tongNgayTre.ToString();
            tongtienphattrehan.Text = tongTienPhat.ToString("N0");

            VeBieuDo();
        }

        private void VeBieuDo()
        {
            chart1.Series.Clear();
            Series series = new Series("Số ngày trễ");
            series.ChartType = SeriesChartType.Column;

            if (tblThueTreHan != null)
            {
                foreach (DataRow row in tblThueTreHan.Rows)
                {
                    int soNgay = row["SoNgayTre"] != DBNull.Value ? Convert.ToInt32(row["SoNgayTre"]) : 0;
                    series.Points.AddXY(row["MaDonDat"].ToString(), soNgay);
                }
            }

            chart1.Series.Add(series);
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

        private string FormatNgayExcel(object value)
        {
            if (value == null || value == DBNull.Value) return "";
            return DateTime.TryParse(value.ToString(), out DateTime d) ? d.ToString("dd/MM/yyyy") : value.ToString();
        }

        private void XuatBaoCaoExcel()
        {
            if (tblThueTreHan == null || tblThueTreHan.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook (*.xls)|*.xls";
            sfd.FileName = "BaoCaoThueTreHan_" + DateTime.Now.ToString("ddMMyyyy_HHmm") + ".xls";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("<?xml version=\"1.0\"?>");
                    sb.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
                    sb.AppendLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");
                    sb.AppendLine("<Worksheet ss:Name=\"BaoCaoThueTreHan\"><Table>");

                    sb.AppendLine("<Row><Cell><Data ss:Type=\"String\">DANH SÁCH THUÊ THIẾT BỊ TRỄ HẠN</Data></Cell></Row>");
                    sb.AppendLine("<Row>" +
                        "<Cell><Data ss:Type=\"String\">Từ ngày</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(msktungay.Text) + "</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Đến ngày</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(mskdenngay.Text) + "</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Khách hàng</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(cbokhachhang.Text) + "</Data></Cell>" +
                        "</Row>");
                    sb.AppendLine("<Row>" +
                        "<Cell><Data ss:Type=\"String\">Tổng số đơn trễ hạn</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(txttongsodontrehan.Text) + "</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Tổng thời gian trễ</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(txttongthoigiantre.Text) + "</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Tổng tiền phạt trễ hạn</Data></Cell><Cell><Data ss:Type=\"String\">" + EscapeXml(tongtienphattrehan.Text) + "</Data></Cell>" +
                        "</Row>");
                    sb.AppendLine("<Row />");
                    sb.AppendLine("<Row>" +
                        "<Cell><Data ss:Type=\"String\">Mã đơn đặt</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Khách hàng</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Tên thiết bị</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Giá thiết bị</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Ngày thuê</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Hạn trả</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Ngày trả thực tế</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Số ngày trễ</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Phí trả trễ</Data></Cell>" +
                        "<Cell><Data ss:Type=\"String\">Trạng thái</Data></Cell>" +
                        "</Row>");

                    foreach (DataRow row in tblThueTreHan.Rows)
                    {
                        decimal giaTB = row["GiaThietBi"] != DBNull.Value ? Convert.ToDecimal(row["GiaThietBi"]) : 0;
                        int soNgayTre = row["SoNgayTre"] != DBNull.Value ? Convert.ToInt32(row["SoNgayTre"]) : 0;
                        decimal phiTraTre = row["PhiTraTre"] != DBNull.Value ? Convert.ToDecimal(row["PhiTraTre"]) : 0;

                        sb.AppendLine("<Row>" +
                            "<Cell><Data ss:Type=\"String\">" + EscapeXml(row["MaDonDat"].ToString()) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"String\">" + EscapeXml(row["TenKH"].ToString()) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"String\">" + EscapeXml(row["TenTB"].ToString()) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"Number\">" + giaTB.ToString(CultureInfo.InvariantCulture) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"String\">" + EscapeXml(FormatNgayExcel(row["NgayThue"])) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"String\">" + EscapeXml(FormatNgayExcel(row["NgayTra"])) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"String\">" + EscapeXml(FormatNgayExcel(row["NgayTraThucTe"])) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"Number\">" + soNgayTre.ToString(CultureInfo.InvariantCulture) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"Number\">" + phiTraTre.ToString(CultureInfo.InvariantCulture) + "</Data></Cell>" +
                            "<Cell><Data ss:Type=\"String\">" + EscapeXml(row["TrangThai"].ToString()) + "</Data></Cell>" +
                            "</Row>");
                    }

                    sb.AppendLine("</Table></Worksheet></Workbook>");
                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                    MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void XuatBaoCao()
        {
            if (tblThueTreHan == null || tblThueTreHan.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV (*.csv)|*.csv";
            sfd.FileName = "BaoCaoThueTreHan.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                {
                    sw.WriteLine("DANH SÁCH THUÊ THIẾT BỊ TRỄ HẠN");
                    sw.WriteLine("Từ ngày," + msktungay.Text + ",Đến ngày," + mskdenngay.Text + ",Khách hàng," + cbokhachhang.Text);
                    sw.WriteLine("Tổng số đơn trễ hạn," + txttongsodontrehan.Text + ",Tổng thời gian trễ," + txttongthoigiantre.Text + ",Tổng tiền phạt trễ hạn," + tongtienphattrehan.Text.Replace(",", ""));
                    sw.WriteLine("Mã đơn đặt,Khách hàng,Tên thiết bị,Giá thiết bị,Ngày thuê,Hạn trả,Ngày trả thực tế,Số ngày trễ,Phí trả trễ,Trạng thái");

                    foreach (DataRow row in tblThueTreHan.Rows)
                    {
                        sw.WriteLine(string.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}",
                            row["MaDonDat"], row["TenKH"], row["TenTB"], row["GiaThietBi"],
                            row["NgayThue"], row["NgayTra"], row["NgayTraThucTe"],
                            row["SoNgayTre"], row["PhiTraTre"], row["TrangThai"]));
                    }
                }
                MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            isLoading = true;
            try
            {
                ResetValues();
                LoadComboKhachHang();
                Load_DataGridView();
            }
            finally
            {
                isLoading = false;
            }
        }

        private void btninra_Click(object sender, EventArgs e)
        {
            Load_DataGridView();
            XuatBaoCaoExcel();
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            XuatBaoCao();
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
