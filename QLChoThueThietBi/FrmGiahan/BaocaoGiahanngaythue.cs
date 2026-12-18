using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using QLChoThueThietBi.Class;

namespace QLChoThueThietBi.FrmGiahan
{
    public partial class BaocaoGiahanngaythue : Form
    {
        private DataTable dtChiTiet;
        private bool dangTaiDuLieu;

        public BaocaoGiahanngaythue()
        {
            InitializeComponent();
        }

        private void BaocaoGiahanngaythue_Load(object sender, EventArgs e)
        {
            txttenkhachhang.ReadOnly = true;
            txttrangthaidonthue.ReadOnly = true;
            txtphigiahan.ReadOnly = true;
            mskngaytrahientai.Enabled = false;

            KhoiTaoKetNoiVaCombo();
            LamMoiForm();
        }

        private void KhoiTaoKetNoiVaCombo()
        {
            try
            {
                Functions.Connect();
                string sql = "SELECT MaDonDat FROM tblDonDatThue ORDER BY MaDonDat DESC";
                Functions.FillCombo(sql, cboMaDon, "MaDonDat", "MaDonDat");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách mã đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            dangTaiDuLieu = true;
            cboMaDon.SelectedIndex = -1;
            dangTaiDuLieu = false;

            txttenkhachhang.Clear();
            mskngaytrahientai.Clear();
            txttrangthaidonthue.Clear();
            mskngaytramoi.Clear();
            txtphigiahan.Clear();

            dtChiTiet = null;
            dataGridView2.DataSource = null;
        }

        private void TaiThongTinDon(string maDon)
        {
            string maSafe = maDon.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(maSafe)) return;

            try
            {
                txttenkhachhang.Text = Functions.GetFieldValues(
                    "SELECT TOP 1 kh.TenKH FROM tblDonDatThue dt " +
                    "INNER JOIN tblKhachThue kh ON dt.MaKH = kh.MaKH " +
                    "WHERE dt.MaDonDat = N'" + maSafe + "'");

                string ngayTraRaw = Functions.GetFieldValues(
                    "SELECT TOP 1 NgayTra FROM tblDonDatThue WHERE MaDonDat = N'" + maSafe + "'");
                mskngaytrahientai.Text = DateTime.TryParse(ngayTraRaw, out DateTime ngayTra)
                    ? ngayTra.ToString("dd/MM/yyyy")
                    : ngayTraRaw;

                string trangThaiTT = Functions.GetFieldValues(
                    "SELECT TOP 1 TrangThai FROM tblThanhToan WHERE MaDonDat = N'" + maSafe + "'");
                if (!string.IsNullOrWhiteSpace(trangThaiTT))
                {
                    txttrangthaidonthue.Text = trangThaiTT;
                }
                else
                {
                    string coBienBanTra = Functions.GetFieldValues(
                        "SELECT TOP 1 bbt.MaBienBanTra FROM tblBanGiao bg " +
                        "INNER JOIN tblBienBanTra bbt ON bg.MaBanGiao = bbt.MaBanGiao " +
                        "WHERE bg.MaDonDat = N'" + maSafe + "'");
                    txttrangthaidonthue.Text = string.IsNullOrWhiteSpace(coBienBanTra)
                        ? "Đang thuê"
                        : "Đã trả (chưa thanh toán)";
                }

                string sqlGrid =
                    "SELECT ct.MaTB AS [Mã thiết bị], " +
                    "       tb.TenTB AS [Tên thiết bị], " +
                    "       CAST(1 AS INT) AS [Số lượng], " +
                    "       tb.GiaThietBi AS [Giá thuê/ngày], " +
                    "       CAST(tb.GiaThietBi AS BIGINT) AS [Thành tiền/ngày] " +
                    "FROM tblChiTietThue ct " +
                    "INNER JOIN tblThietBi tb ON ct.MaTB = tb.MaTB " +
                    "WHERE ct.MaDonDat = N'" + maSafe + "'";

                dtChiTiet = Functions.GetDataToTable(sqlGrid);
                dataGridView2.DataSource = dtChiTiet;
                dataGridView2.AllowUserToAddRows = false;
                dataGridView2.ReadOnly = true;

                if (dataGridView2.Columns.Count >= 5)
                {
                    dataGridView2.Columns[3].DefaultCellStyle.Format = "N0";
                    dataGridView2.Columns[4].DefaultCellStyle.Format = "N0";
                }

                mskngaytramoi.Clear();
                txtphigiahan.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool DocVaKiemTraGiaHan(out string maDon, out DateTime ngayCu, out DateTime ngayMoi)
        {
            maDon = "";
            ngayCu = DateTime.MinValue;
            ngayMoi = DateTime.MinValue;

            if (cboMaDon.SelectedIndex == -1 || cboMaDon.SelectedValue == null || cboMaDon.SelectedValue is DataRowView)
            {
                MessageBox.Show("Vui lòng chọn mã đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            maDon = cboMaDon.SelectedValue.ToString().Trim();

            if (!DateTime.TryParseExact(mskngaytrahientai.Text.Trim(), "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayCu))
            {
                MessageBox.Show("Ngày trả hiện tại không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string rawMoi = mskngaytramoi.Text.Trim();
            if (!DateTime.TryParseExact(rawMoi, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayMoi))
            {
                MessageBox.Show("Nhập ngày trả mới theo định dạng dd/MM/yyyy.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskngaytramoi.Focus();
                return false;
            }

            if (ngayMoi.Date <= ngayCu.Date)
            {
                MessageBox.Show("Ngày trả mới phải lớn hơn ngày trả hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                mskngaytramoi.Focus();
                return false;
            }

            if (dtChiTiet == null || dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Đơn này chưa có thiết bị để gia hạn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private decimal TinhPhi(DateTime ngayCu, DateTime ngayMoi)
        {
            int soNgay = (ngayMoi.Date - ngayCu.Date).Days;
            if (soNgay <= 0 || dtChiTiet == null) return 0;

            decimal tongNgay = 0;
            foreach (DataRow r in dtChiTiet.Rows)
            {
                if (r["Thành tiền/ngày"] != DBNull.Value)
                    tongNgay += Convert.ToDecimal(r["Thành tiền/ngày"]);
            }
            return tongNgay * soNgay;
        }

        private bool KiemTraTrungLich(string maDon, DateTime ngayCu, DateTime ngayMoi, out string thongBao)
        {
            string maSafe = maDon.Replace("'", "''");
            string tuSql = ngayCu.AddDays(1).ToString("yyyy-MM-dd") + " 00:00:00";
            string denSql = ngayMoi.ToString("yyyy-MM-dd") + " 23:59:59";

            string sql =
                "SELECT DISTINCT ctKhac.MaTB, tb.TenTB, dtKhac.MaDonDat " +
                "FROM tblChiTietThue ctHT " +
                "INNER JOIN tblChiTietThue ctKhac ON ctHT.MaTB = ctKhac.MaTB " +
                "INNER JOIN tblDonDatThue dtKhac ON ctKhac.MaDonDat = dtKhac.MaDonDat " +
                "INNER JOIN tblThietBi tb ON ctKhac.MaTB = tb.MaTB " +
                "WHERE ctHT.MaDonDat = N'" + maSafe + "' " +
                "  AND dtKhac.MaDonDat <> N'" + maSafe + "' " +
                "  AND NOT EXISTS (" +
                "      SELECT 1 FROM tblBanGiao bg " +
                "      INNER JOIN tblBienBanTra bbt ON bg.MaBanGiao = bbt.MaBanGiao " +
                "      WHERE bg.MaDonDat = dtKhac.MaDonDat" +
                "  ) " +
                "  AND dtKhac.NgayThue <= '" + denSql + "' " +
                "  AND dtKhac.NgayTra >= '" + tuSql + "'";

            DataTable dtTrung = Functions.GetDataToTable(sql);
            if (dtTrung != null && dtTrung.Rows.Count > 0)
            {
                var ds = new List<string>();
                foreach (DataRow r in dtTrung.Rows)
                    ds.Add($"{r["MaTB"]} - {r["TenTB"]} (đơn {r["MaDonDat"]})");

                thongBao = "Bị trùng lịch:\n- " + string.Join("\n- ", ds);
                return false;
            }

            int soNgay = (ngayMoi.Date - ngayCu.Date).Days;
            decimal phi = TinhPhi(ngayCu, ngayMoi);
            thongBao = $"Lịch trống hợp lệ (+{soNgay} ngày). Phí dự kiến: {phi:N0} VNĐ.";
            return true;
        }

        private void cboMaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDuLieu) return;
            if (cboMaDon.SelectedIndex == -1 || cboMaDon.SelectedValue == null || cboMaDon.SelectedValue is DataRowView)
                return;

            TaiThongTinDon(cboMaDon.SelectedValue.ToString());
        }

        private void btnkiemtra_Click(object sender, EventArgs e)
        {
            if (!DocVaKiemTraGiaHan(out string maDon, out DateTime ngayCu, out DateTime ngayMoi)) return;

            decimal phi = TinhPhi(ngayCu, ngayMoi);
            txtphigiahan.Text = phi.ToString("N0");

            bool ok = KiemTraTrungLich(maDon, ngayCu, ngayMoi, out string msg);
            MessageBox.Show(msg, "Kiểm tra lịch trống", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void btngiahan_Click(object sender, EventArgs e)
        {
            if (!DocVaKiemTraGiaHan(out string maDon, out DateTime ngayCu, out DateTime ngayMoi)) return;

            decimal phi = TinhPhi(ngayCu, ngayMoi);
            txtphigiahan.Text = phi.ToString("N0");

            if (!KiemTraTrungLich(maDon, ngayCu, ngayMoi, out string loi))
            {
                MessageBox.Show(loi, "Không thể gia hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult ans = MessageBox.Show(
                $"Gia hạn đơn {maDon} đến {ngayMoi:dd/MM/yyyy} với phí {phi:N0} VNĐ?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ans != DialogResult.Yes) return;

            try
            {
                string maSafe = maDon.Replace("'", "''");
                Functions.RunSql(
                    "UPDATE tblDonDatThue SET NgayTra = '" + ngayMoi.ToString("yyyy-MM-dd") + " 18:00:00' " +
                    "WHERE MaDonDat = N'" + maSafe + "'");

                string maGH = ("GH" + DateTime.Now.ToString("HHmmssff"));
                if (maGH.Length > 10) maGH = maGH.Substring(0, 10);

                string maNV = Functions.GetFieldValues("SELECT TOP 1 MaNV FROM tblDonDatThue WHERE MaDonDat = N'" + maSafe + "'");
                if (string.IsNullOrWhiteSpace(maNV)) maNV = "NV03";

                Functions.RunSql(
                    "INSERT INTO tblGiaHan (MaGiaHan, MaDonDat, MaNV, NgayGiaHan, NgayTraBanDau, NgayTraMoi, PhiGiaHan) " +
                    "VALUES (N'" + maGH + "', N'" + maSafe + "', N'" + maNV.Replace("'", "''") + "', GETDATE(), " +
                    "'" + ngayCu.ToString("yyyy-MM-dd") + " 18:00:00', '" + ngayMoi.ToString("yyyy-MM-dd") + " 18:00:00', " +
                    phi.ToString(CultureInfo.InvariantCulture) + ")");

                mskngaytrahientai.Text = ngayMoi.ToString("dd/MM/yyyy");
                mskngaytramoi.Clear();
                TaiThongTinDon(maDon);

                MessageBox.Show("Gia hạn thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gia hạn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            KhoiTaoKetNoiVaCombo();
        }

        private void btntimkiem_Click(object sender, EventArgs e)
        {
            if (cboMaDon.SelectedIndex == -1 || cboMaDon.SelectedValue == null || cboMaDon.SelectedValue is DataRowView)
            {
                MessageBox.Show("Chọn mã đơn cần tìm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            TaiThongTinDon(cboMaDon.SelectedValue.ToString());
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }
    }
}
