using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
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
        private int printRowIndex = 0;

        public FrmBaocaothuechuatra()
        {
            InitializeComponent();
        }

        private void FrmBaocaothuechuatra_Load(object sender, EventArgs e)
        {
            Functions.Connect();

            txttongsodontrehan.Enabled = false;
            txttongthoigiantre.Enabled = false;
            tongtienphattrehan.Enabled = false;

            ResetValues();
            Load_DataGridView();
        }

        private void ResetValues()
        {
            msktungay.Text = "";
            mskdenngay.Text = "";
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

        private void InBaoCao()
        {
            if (tblThueTreHan == null || tblThueTreHan.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            g.DrawString("DANH SÁCH THUÊ THIẾT BỊ TRỄ HẠN", fontTitle, Brushes.Black, left, y);
            y += 30;

            g.DrawString($"Từ ngày: {msktungay.Text}   |   Đến ngày: {mskdenngay.Text}", fontMeta, Brushes.Black, left, y);
            y += 20;

            g.DrawString($"Tổng đơn trễ: {txttongsodontrehan.Text}   |   Tổng ngày trễ: {txttongthoigiantre.Text}   |   Tổng tiền phạt: {tongtienphattrehan.Text} VNĐ", fontMeta, Brushes.Black, left, y);
            y += 28;

            string[] headers = { "Mã đơn", "Khách hàng", "Tên thiết bị", "Giá TB", "Ngày thuê", "Hạn trả", "Ngày trả TT", "Ngày trễ", "Phí trễ", "Trạng thái" };
            int[] widths = { 75, 130, 145, 80, 75, 75, 80, 60, 80, 95 };

            int x = left;
            int rowHeight = 24;
            for (int i = 0; i < headers.Length; i++)
            {
                Rectangle rect = new Rectangle(x, y, widths[i], rowHeight);
                g.FillRectangle(Brushes.LightGray, rect);
                g.DrawRectangle(Pens.Black, rect);
                g.DrawString(headers[i], fontHeader, Brushes.Black, new RectangleF(x + 2, y + 4, widths[i] - 4, rowHeight - 4));
                x += widths[i];
            }
            y += rowHeight;

            while (printRowIndex < tblThueTreHan.Rows.Count)
            {
                if (y + rowHeight > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataRow row = tblThueTreHan.Rows[printRowIndex];
                string ngayThue = DateTime.TryParse(row["NgayThue"].ToString(), out DateTime d1) ? d1.ToString("dd/MM/yyyy") : "";
                string hanTra = DateTime.TryParse(row["NgayTra"].ToString(), out DateTime d2) ? d2.ToString("dd/MM/yyyy") : "";
                string ngayTraTT = DateTime.TryParse(row["NgayTraThucTe"].ToString(), out DateTime d3) ? d3.ToString("dd/MM/yyyy") : "";
                decimal giaTB = row["GiaThietBi"] != DBNull.Value ? Convert.ToDecimal(row["GiaThietBi"]) : 0;
                int soNgayTre = row["SoNgayTre"] != DBNull.Value ? Convert.ToInt32(row["SoNgayTre"]) : 0;
                decimal phiTraTre = row["PhiTraTre"] != DBNull.Value ? Convert.ToDecimal(row["PhiTraTre"]) : 0;

                string[] values =
                {
                    row["MaDonDat"].ToString(),
                    row["TenKH"].ToString(),
                    row["TenTB"].ToString(),
                    giaTB.ToString("N0"),
                    ngayThue,
                    hanTra,
                    ngayTraTT,
                    soNgayTre.ToString(),
                    phiTraTre.ToString("N0"),
                    row["TrangThai"].ToString()
                };

                x = left;
                for (int i = 0; i < values.Length; i++)
                {
                    Rectangle rect = new Rectangle(x, y, widths[i], rowHeight);
                    g.DrawRectangle(Pens.Black, rect);
                    StringFormat sf = (i == 3 || i == 7 || i == 8)
                        ? new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center }
                        : new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                    g.DrawString(values[i], fontCell, Brushes.Black, new RectangleF(x + 2, y, widths[i] - 4, rowHeight), sf);
                    x += widths[i];
                }

                y += rowHeight;
                printRowIndex++;
            }

            e.HasMorePages = false;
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
                    sw.WriteLine("Từ ngày," + msktungay.Text + ",Đến ngày," + mskdenngay.Text);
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

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            Load_DataGridView();
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            ResetValues();
            Load_DataGridView();
        }

        private void btninra_Click(object sender, EventArgs e)
        {
            Load_DataGridView();
            InBaoCao();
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
