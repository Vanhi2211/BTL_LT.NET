using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLChoThueThietBi;

namespace QLChoThueThietBi.FrmBaocao
{
    public partial class BaocaoGiahanngaythue : Form
    {
        DataTable tblThietBiDangThue;

        public BaocaoGiahanngaythue()
        {
            InitializeComponent();
        }

        private void BaocaoGiahanngaythue_Load(object sender, EventArgs e)
        {
            Function.Connect();

            LoadComboMaDon();

            txttenkhachhang.Enabled = false;
            mskngaytrahientai.Enabled = false;
            txttrangthaidonthue.Enabled = false;
            txtphigiahan.Enabled = false;

            ResetValues();
        }

        private void LoadComboMaDon()
        {
            string sql = "SELECT MaDonDat FROM tblDonDatThue ORDER BY MaDonDat DESC";
            Function.FillCombo(sql, cboMaDon, "MaDonDat", "MaDonDat");
            cboMaDon.SelectedIndex = -1;
        }

        private void ResetValues()
        {
            cboMaDon.SelectedIndex = -1;
            txttenkhachhang.Text = "";
            mskngaytrahientai.Text = "";
            txttrangthaidonthue.Text = "";
            mskngaytramoi.Text = "";
            txtphigiahan.Text = "";
            dataGridView2.DataSource = null;
            tblThietBiDangThue = null;
        }

        private void Load_DataGridView(string maDonDat)
        {
            string sql = "SELECT ct.MaTB, tb.TenTB, ct.PhiTraTre AS SoLuong, tb.GiaThietBi AS GiaThueTheoNgay, " +
                         "(CAST(1 AS BIGINT) * tb.GiaThietBi) AS ThanhTienNgay " +
                         "FROM tblChiTietThue ct " +
                         "INNER JOIN tblThietBi tb ON ct.MaTB = tb.MaTB " +
                         "WHERE ct.MaDonDat = N'" + maDonDat.Replace("'", "''") + "'";

            tblThietBiDangThue = Function.GetDataToTable(sql);
            dataGridView2.DataSource = tblThietBiDangThue;

            if (dataGridView2.Columns.Count >= 5)
            {
                dataGridView2.Columns[0].HeaderText = "Mã thiết bị";
                dataGridView2.Columns[1].HeaderText = "Tên thiết bị";
                dataGridView2.Columns[2].HeaderText = "Số lượng";
                dataGridView2.Columns[3].HeaderText = "Giá thuê/ngày";
                dataGridView2.Columns[4].HeaderText = "Thành tiền/ngày";

                dataGridView2.Columns[0].Width = 110;
                dataGridView2.Columns[1].Width = 250;
                dataGridView2.Columns[2].Width = 100;
                dataGridView2.Columns[3].Width = 140;
                dataGridView2.Columns[4].Width = 150;

                dataGridView2.Columns[3].DefaultCellStyle.Format = "N0";
                dataGridView2.Columns[4].DefaultCellStyle.Format = "N0";
            }

            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void cboMaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMaDon.SelectedIndex == -1 || cboMaDon.SelectedValue == null || cboMaDon.SelectedValue is DataRowView)
                return;

            string maDonDat = cboMaDon.SelectedValue.ToString().Trim();
            if (string.IsNullOrEmpty(maDonDat))
                return;

            string maSafe = maDonDat.Replace("'", "''");

            txttenkhachhang.Text = Function.GetFieldValues(
                "SELECT kh.TenKH FROM tblDonDatThue dt " +
                "INNER JOIN tblKhachThue kh ON dt.MaKH = kh.MaKH " +
                "WHERE dt.MaDonDat = N'" + maSafe + "'");

            string ngayTraRaw = Function.GetFieldValues(
                "SELECT NgayTra FROM tblDonDatThue WHERE MaDonDat = N'" + maSafe + "'");
            if (DateTime.TryParse(ngayTraRaw, out DateTime dtNgayTra))
                mskngaytrahientai.Text = dtNgayTra.ToString("dd/MM/yyyy");
            else
                mskngaytrahientai.Text = ngayTraRaw;

            txttrangthaidonthue.Text = Function.GetFieldValues(
                "SELECT TrangThai FROM tblThanhToan WHERE MaDonDat = N'" + maSafe + "'");

            mskngaytramoi.Text = "";
            txtphigiahan.Text = "";

            Load_DataGridView(maDonDat);
        }

        private bool KiemTraDuLieuGiaHan(out string maDonDat, out DateTime ngayCu, out DateTime ngayMoi)
        {
            maDonDat = "";
            ngayCu = DateTime.MinValue;
            ngayMoi = DateTime.MinValue;

            if (cboMaDon.SelectedIndex == -1 || cboMaDon.SelectedValue == null)
            {
                MessageBox.Show("Bạn phải chọn mã đơn đặt thuê!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMaDon.Focus();
                return false;
            }

            maDonDat = cboMaDon.SelectedValue.ToString().Trim();

            if (!DateTime.TryParseExact(mskngaytrahientai.Text.Trim(), "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayCu))
            {
                MessageBox.Show("Ngày trả hiện tại của đơn không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string ngayMoiStr = mskngaytramoi.Text.Trim();
            if (!DateTime.TryParseExact(ngayMoiStr, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayMoi))
            {
                MessageBox.Show("Vui lòng nhập ngày trả mới đúng định dạng dd/MM/yyyy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskngaytramoi.Focus();
                return false;
            }

            if (ngayMoi.Date <= ngayCu.Date)
            {
                MessageBox.Show("Ngày trả mới phải lớn hơn ngày trả hiện tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskngaytramoi.Focus();
                return false;
            }

            if (tblThietBiDangThue == null || tblThietBiDangThue.Rows.Count == 0)
            {
                MessageBox.Show("Đơn đặt thuê này chưa có chi tiết thiết bị để gia hạn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool KiemTraLichTrongThietBi(string maDonDat, DateTime tuNgay, DateTime denNgay, out string thongBao)
        {
            string maSafe = maDonDat.Replace("'", "''");
            string tuNgaySql = tuNgay.ToString("yyyy-MM-dd");
            string denNgaySql = denNgay.ToString("yyyy-MM-dd");

            // Kiểm tra các đơn khác có cùng thiết bị và khoảng thời gian thuê giao nhau
            string sqlTrung = "SELECT DISTINCT ctKhac.MaTB, tb.TenTB, dtKhac.MaDonDat " +
                              "FROM tblChiTietThue ctHienTai " +
                              "INNER JOIN tblChiTietThue ctKhac ON ctHienTai.MaTB = ctKhac.MaTB " +
                              "INNER JOIN tblDonDatThue dtKhac ON ctKhac.MaDonDat = dtKhac.MaDonDat " +
                              "INNER JOIN tblThietBi tb ON ctKhac.MaTB = tb.MaTB " +
                              "WHERE ctHienTai.MaDonDat = N'" + maSafe + "' " +
                              "AND dtKhac.MaDonDat <> N'" + maSafe + "' " +
                              "AND NOT EXISTS (" +
                              "    SELECT 1 FROM tblBanGiao bg " +
                              "    INNER JOIN tblBienBanTra bbt ON bg.MaBanGiao = bbt.MaBanGiao " +
                              "    WHERE bg.MaDonDat = dtKhac.MaDonDat" +
                              ") " +
                              "AND dtKhac.NgayThue <= '" + denNgaySql + "' " +
                              "AND dtKhac.NgayTra >= '" + tuNgaySql + "'";

            DataTable dtTrung = Function.GetDataToTable(sqlTrung);
            if (dtTrung != null && dtTrung.Rows.Count > 0)
            {
                List<string> dsLoi = new List<string>();
                foreach (DataRow r in dtTrung.Rows)
                {
                    dsLoi.Add(r["MaTB"].ToString() + " - " + r["TenTB"].ToString() + " (trùng đơn " + r["MaDonDat"].ToString() + ")");
                }
                thongBao = "Không thể gia hạn vì thiết bị bị trùng lịch ở đơn khác:\n- " + string.Join("\n- ", dsLoi);
                return false;
            }

            int soNgay = (denNgay.Date - tuNgay.Date).Days;
            decimal phi = TinhPhiGiaHan(ngayCu: tuNgay, ngayMoi: denNgay);
            thongBao = "Lịch trống hợp lệ! Có thể gia hạn thêm " + soNgay + " ngày.\n" +
                       "Phí gia hạn dự kiến: " + phi.ToString("N0") + " VNĐ";
            return true;
        }

        private decimal TinhPhiGiaHan(DateTime ngayCu, DateTime ngayMoi)
        {
            int soNgay = (ngayMoi.Date - ngayCu.Date).Days;
            if (soNgay <= 0 || tblThietBiDangThue == null)
                return 0;

            decimal tongMotNgay = 0;
            foreach (DataRow row in tblThietBiDangThue.Rows)
            {
                if (row["ThanhTienNgay"] != DBNull.Value)
                    tongMotNgay += Convert.ToDecimal(row["ThanhTienNgay"]);
            }

            return tongMotNgay * soNgay;
        }

        private void btnkiemtra_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieuGiaHan(out string maDonDat, out DateTime ngayCu, out DateTime ngayMoi))
                return;

            decimal phi = TinhPhiGiaHan(ngayCu, ngayMoi);
            txtphigiahan.Text = phi.ToString("N0");

            // Kiểm tra từ sau ngày trả cũ đến ngày trả mới
            bool hopLe = KiemTraLichTrongThietBi(maDonDat, ngayCu.AddDays(1), ngayMoi, out string thongBao);
            MessageBox.Show(thongBao, "Kiểm tra lịch trống", MessageBoxButtons.OK,
                hopLe ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void btngiahan_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieuGiaHan(out string maDonDat, out DateTime ngayCu, out DateTime ngayMoi))
                return;

            decimal phi = TinhPhiGiaHan(ngayCu, ngayMoi);
            txtphigiahan.Text = phi.ToString("N0");

            if (!KiemTraLichTrongThietBi(maDonDat, ngayCu.AddDays(1), ngayMoi, out string thongBaoLoi))
            {
                MessageBox.Show(thongBaoLoi, "Không thể gia hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Xác nhận gia hạn đơn " + maDonDat + " đến ngày " + ngayMoi.ToString("dd/MM/yyyy") +
                "\nPhí gia hạn: " + phi.ToString("N0") + " VNĐ?",
                "Xác nhận gia hạn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            string sqlUpdate = "UPDATE tblDonDatThue " +
                             "SET NgayTra = '" + ngayMoi.ToString("yyyy-MM-dd") + "' " +
                             "WHERE MaDonDat = N'" + maDonDat.Replace("'", "''") + "'";

            Function.RunSql(sqlUpdate);
            mskngaytrahientai.Text = ngayMoi.ToString("dd/MM/yyyy");
            mskngaytramoi.Text = "";

            MessageBox.Show("Gia hạn ngày thuê thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            ResetValues();
            LoadComboMaDon();
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            if (cboMaDon.SelectedIndex != -1 && cboMaDon.SelectedValue != null)
            {
                cboMaDon_SelectedIndexChanged(sender, e);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn mã đơn đặt thuê cần tìm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cboMaDon.Focus();
            }
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Các event đã khai báo sẵn trong Designer
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e) { }
    }
}
