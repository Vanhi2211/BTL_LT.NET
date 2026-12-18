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

        public FrmBaocaothuechuatra()
        {
            InitializeComponent();
        }

        private void FrmBaocaothuechuatra_Load(object sender, EventArgs e)
        {
            Functions.Connect();

            LoadComboKhachHang();

            txttongsodontrehan.Enabled = false;
            txttongthoigiantre.Enabled = false;
            tongtienphattrehan.Enabled = false;

            ResetValues();
            Load_DataGridView();
        }

        private void LoadComboKhachHang()
        {
            string sql = "SELECT MaKH, TenKH FROM tblKhachThue ORDER BY TenKH";
            Functions.FillCombo(sql, cbokhachhang, "MaKH", "TenKH");
            cbokhachhang.SelectedIndex = -1;
        }

        private void ResetValues()
        {
            msktungay.Text = "";
            mskdenngay.Text = "";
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
            string sql = "SELECT DISTINCT dt.MaDonDat, kh.TenKH, tb.TenTB, ct.SoLuong, " +
                         "dt.NgayThue, dt.NgayTra, bbt.NgayTraThucTe, " +
                         "CASE WHEN DATEDIFF(DAY, dt.NgayTra, GETDATE()) > 0 " +
                         "THEN DATEDIFF(DAY, dt.NgayTra, GETDATE()) ELSE 0 END AS SoNgayTre, " +
                         "ISNULL(bbt.PhuPhiTre, 0) AS PhuPhiTre, dt.TrangThai " +
                         "FROM tblDonDatThue dt " +
                         "INNER JOIN tblKhachThue kh ON dt.MaKH = kh.MaKH " +
                         "LEFT JOIN tblChiTietThue ct ON dt.MaDonDat = ct.MaDonDat " +
                         "LEFT JOIN tblThietBi tb ON ct.MaTB = tb.MaTB " +
                         "LEFT JOIN tblBanGiao bg ON dt.MaDonDat = bg.MaDonDat " +
                         "LEFT JOIN tblBienBanTra bbt ON bg.MaBanGiao = bbt.MaBanGiao " +
                         "WHERE (bbt.MaBienBanTra IS NULL OR bbt.NgayTraThucTe IS NULL) " +
                         "AND dt.NgayTra < GETDATE()";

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

            if (cbokhachhang.SelectedIndex != -1 && cbokhachhang.SelectedValue != null)
            {
                string maKH = cbokhachhang.SelectedValue.ToString().Replace("'", "''");
                sql += " AND dt.MaKH = N'" + maKH + "'";
            }

            tblThueTreHan = Functions.GetDataToTable(sql);
            dataGridView1.DataSource = tblThueTreHan;

            if (dataGridView1.Columns.Count >= 10)
            {
                dataGridView1.Columns[0].HeaderText = "Mã đơn đặt";
                dataGridView1.Columns[1].HeaderText = "Khách hàng";
                dataGridView1.Columns[2].HeaderText = "Tên thiết bị";
                dataGridView1.Columns[3].HeaderText = "Số lượng";
                dataGridView1.Columns[4].HeaderText = "Ngày thuê";
                dataGridView1.Columns[5].HeaderText = "Hạn trả";
                dataGridView1.Columns[6].HeaderText = "Ngày trả thực tế";
                dataGridView1.Columns[7].HeaderText = "Số ngày trễ";
                dataGridView1.Columns[8].HeaderText = "Phụ phí trễ";
                dataGridView1.Columns[9].HeaderText = "Trạng thái";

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

                if (row["PhuPhiTre"] != DBNull.Value)
                    tongTienPhat += Convert.ToDecimal(row["PhuPhiTre"]);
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
                    sw.WriteLine("Mã đơn đặt,Khách hàng,Tên thiết bị,Số lượng,Ngày thuê,Hạn trả,Ngày trả thực tế,Số ngày trễ,Phụ phí trễ,Trạng thái");

                    foreach (DataRow row in tblThueTreHan.Rows)
                    {
                        sw.WriteLine(string.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}",
                            row["MaDonDat"], row["TenKH"], row["TenTB"], row["SoLuong"],
                            row["NgayThue"], row["NgayTra"], row["NgayTraThucTe"],
                            row["SoNgayTre"], row["PhuPhiTre"], row["TrangThai"]));
                    }
                }
                MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            ResetValues();
            LoadComboKhachHang();
            Load_DataGridView();
        }

        private void btninra_Click(object sender, EventArgs e)
        {
            Load_DataGridView();
            XuatBaoCao();
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            XuatBaoCao();
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Các event đã khai báo sẵn trong Designer
        private void chart1_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }

       
}
}
