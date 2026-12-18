using QLChoThueThietBi.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace QLChoThueThietBi.FrmLapDonDatThue
{
    public partial class FrmLapDonDatThue : Form
    {
        private readonly DataTable dtChiTiet = new DataTable();
        private bool _isLoadingCombo = false;

        public FrmLapDonDatThue()
        {
            InitializeComponent();
            this.Load += FrmLapDonDatThue_Load;
        }

        private void FrmLapDonDatThue_Load(object sender, EventArgs e)
        {
            try
            {
                Functions.Connect();

                KhoiTaoBangChiTiet();
                LoadComboKhachThue();
                LoadComboNhanVien();
                LoadComboThietBi();
                CauHinhGridChiTiet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu form: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CauHinhGridChiTiet()
        {
            dgvChitietthietbithue.AutoGenerateColumns = true;
            dgvChitietthietbithue.ReadOnly = true;
            dgvChitietthietbithue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChitietthietbithue.MultiSelect = false;
            dgvChitietthietbithue.AllowUserToAddRows = false;
        }

        private void LoadComboKhachThue()
        {
            // Kiểm tra lại tên bảng/cột thật trong CSDL của nhóm
            const string sql = "SELECT MaKH, TenKH FROM tblKhachThue ORDER BY TenKH";
            using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                _isLoadingCombo = true;
                cboKhachthue.DisplayMember = "TenKH";
                cboKhachthue.ValueMember = "MaKH";
                cboKhachthue.DataSource = dt;
                cboKhachthue.SelectedIndex = -1;
                _isLoadingCombo = false;
            }
        }

        private void LoadComboNhanVien()
        {
            // Kiểm tra lại tên bảng/cột thật trong CSDL của nhóm
            const string sql = "SELECT MaNV, TenNV FROM tblTaiKhoan ORDER BY TenNV";
            using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                _isLoadingCombo = true;
                cboNhanvien.DisplayMember = "TenNV";
                cboNhanvien.ValueMember = "MaNV";
                cboNhanvien.DataSource = dt;
                cboNhanvien.SelectedIndex = -1;
                _isLoadingCombo = false;
            }
        }

        private void LoadComboThietBi()
        {
            const string sql = "SELECT MaTB, TenTB, GiaThietBi FROM tblThietBi ORDER BY TenTB";
            using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                _isLoadingCombo = true;
                cboThietbi.DisplayMember = "TenTB";
                cboThietbi.ValueMember = "MaTB";
                cboThietbi.DataSource = dt;
                cboThietbi.SelectedIndex = -1;
                _isLoadingCombo = false;

                txtDongia.Clear();
            }
        }

        private void KhoiTaoBangChiTiet()
        {
            dtChiTiet.Clear();
            dtChiTiet.Columns.Clear();
            dtChiTiet.Columns.Add("MaTB", typeof(string));
            dtChiTiet.Columns.Add("TenTB", typeof(string));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));
            dtChiTiet.Columns.Add("SoNgay", typeof(int));
            dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dgvChitietthietbithue.DataSource = dtChiTiet;
            CapNhatTongTienHienThi();
        }

        private decimal TinhTongTienDecimal()
        {
            decimal tong = 0m;
            foreach (DataRow r in dtChiTiet.Rows)
            {
                tong += Convert.ToDecimal(r["ThanhTien"]);
            }
            return tong;
        }

        private void CapNhatTongTienHienThi()
        {
            txtTongtiendatthue.Text = TinhTongTienDecimal().ToString("N0", CultureInfo.InvariantCulture);
        }

        // Nhớ kiểm tra Designer xem event SelectedIndexChanged của cboThietbi đã trỏ đúng hàm này chưa
        private void cboThietBi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingCombo || cboThietbi.SelectedIndex < 0 || !(cboThietbi.SelectedItem is DataRowView drv))
            {
                txtDongia.Clear();
                return;
            }

            decimal gia = drv["GiaThietBi"] == DBNull.Value ? 0m : Convert.ToDecimal(drv["GiaThietBi"]);
            txtDongia.Text = gia.ToString("N0", CultureInfo.InvariantCulture);
        }

        private bool CoTrungLich(string maTB, DateTime ngayThue, DateTime ngayTra, SqlTransaction tran = null)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM tblChiTietDonDat ct
                INNER JOIN tblDonDatThue d ON ct.MaDon = d.MaDon
                WHERE ct.MaTB = @MaTB
                  AND d.NgayThue < @NgayTra
                  AND d.NgayTra > @NgayThue";

            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
            {
                cmd.Parameters.Add("@MaTB", SqlDbType.NVarChar, 50).Value = maTB;
                cmd.Parameters.Add("@NgayThue", SqlDbType.DateTime).Value = ngayThue;
                cmd.Parameters.Add("@NgayTra", SqlDbType.DateTime).Value = ngayTra;

                int soDonTrung = Convert.ToInt32(cmd.ExecuteScalar());
                return soDonTrung > 0;
            }
        }

        private void btnKiemTraLichTrong_Click(object sender, EventArgs e)
        {
            if (cboThietbi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần kiểm tra.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryLayKhoangThoiGian(out DateTime ngayThue, out DateTime ngayTra))
                return;

            try
            {
                Functions.Connect();
                string maTB = cboThietbi.SelectedValue.ToString();

                if (CoTrungLich(maTB, ngayThue, ngayTra))
                {
                    MessageBox.Show("Thiết bị đã có lịch đặt trùng trong khoảng thời gian này!",
                        "Trùng lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Thiết bị đang trống lịch trong khoảng thời gian này.",
                        "Còn trống", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra lịch: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemVaoDon_Click(object sender, EventArgs e)
        {
            if (cboThietbi.SelectedValue == null || !(cboThietbi.SelectedItem is DataRowView drv))
            {
                MessageBox.Show("Vui lòng chọn thiết bị.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryLayKhoangThoiGian(out DateTime ngayThue, out DateTime ngayTra))
                return;

            if (!decimal.TryParse(txtDongia.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal donGia)
                && !decimal.TryParse(txtDongia.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out donGia))
            {
                donGia = drv["GiaThietBi"] == DBNull.Value ? 0m : Convert.ToDecimal(drv["GiaThietBi"]);
            }

            int soNgay = Math.Max(1, (int)Math.Ceiling((ngayTra - ngayThue).TotalDays));
            decimal thanhTien = donGia * soNgay;
            string maTB = cboThietbi.SelectedValue.ToString();
            string tenTB = drv["TenTB"]?.ToString() ?? string.Empty;

            DataRow existingRow = null;
            foreach (DataRow r in dtChiTiet.Rows)
            {
                if (string.Equals(r["MaTB"]?.ToString(), maTB, StringComparison.OrdinalIgnoreCase))
                {
                    existingRow = r;
                    break;
                }
            }

            if (existingRow != null)
            {
                existingRow["DonGia"] = donGia;
                existingRow["SoNgay"] = soNgay;
                existingRow["ThanhTien"] = thanhTien;
            }
            else
            {
                dtChiTiet.Rows.Add(maTB, tenTB, donGia, soNgay, thanhTien);
            }

            CapNhatTongTienHienThi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChitietthietbithue.CurrentRow?.DataBoundItem is DataRowView drv)
            {
                drv.Row.Delete();
                dtChiTiet.AcceptChanges();
                CapNhatTongTienHienThi();
                return;
            }

            MessageBox.Show("Vui lòng chọn dòng thiết bị cần xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnLuuDon_Click(object sender, EventArgs e)
        {
            string maDon = txtMadondat.Text.Trim();
            if (string.IsNullOrWhiteSpace(maDon))
            {
                MessageBox.Show("Vui lòng nhập Mã đơn đặt.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMadondat.Focus();
                return;
            }

            if (cboKhachthue.SelectedValue == null || cboNhanvien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Khách thuê và Nhân viên.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Đơn đặt thuê chưa có thiết bị nào.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryLayKhoangThoiGian(out DateTime ngayThue, out DateTime ngayTra))
                return;

            decimal tienCoc = 0m;
            if (!string.IsNullOrWhiteSpace(txtTiencoc.Text))
            {
                if (!decimal.TryParse(txtTiencoc.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out tienCoc)
                    && !decimal.TryParse(txtTiencoc.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out tienCoc))
                {
                    MessageBox.Show("Tiền cọc không hợp lệ.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTiencoc.Focus();
                    return;
                }
            }

            decimal tongTien = TinhTongTienDecimal();

            try
            {
                Functions.Connect();
                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    try
                    {
                        // Kiểm tra trùng lịch ngay trong transaction để tránh race condition
                        foreach (DataRow r in dtChiTiet.Rows)
                        {
                            string maTB = r["MaTB"].ToString();
                            if (CoTrungLich(maTB, ngayThue, ngayTra, tran))
                            {
                                throw new InvalidOperationException($"Thiết bị [{maTB}] đã bị trùng lịch trong khoảng thời gian đã chọn.");
                            }
                        }

                        const string sqlDon = @"
                            INSERT INTO tblDonDatThue
                                (MaDon, MaKH, MaNV, NgayThue, NgayTra, TienCoc, TongTien)
                            VALUES
                                (@MaDon, @MaKH, @MaNV, @NgayThue, @NgayTra, @TienCoc, @TongTien)";

                        using (SqlCommand cmdDon = new SqlCommand(sqlDon, Functions.Conn, tran))
                        {
                            cmdDon.Parameters.Add("@MaDon", SqlDbType.NVarChar, 50).Value = maDon;
                            cmdDon.Parameters.Add("@MaKH", SqlDbType.NVarChar, 50).Value = cboKhachthue.SelectedValue.ToString();
                            cmdDon.Parameters.Add("@MaNV", SqlDbType.NVarChar, 50).Value = cboNhanvien.SelectedValue.ToString();
                            cmdDon.Parameters.Add("@NgayThue", SqlDbType.DateTime).Value = ngayThue;
                            cmdDon.Parameters.Add("@NgayTra", SqlDbType.DateTime).Value = ngayTra;
                            cmdDon.Parameters.Add("@TienCoc", SqlDbType.Decimal).Value = tienCoc;
                            cmdDon.Parameters.Add("@TongTien", SqlDbType.Decimal).Value = tongTien;
                            cmdDon.ExecuteNonQuery();
                        }

                        const string sqlCT = @"
                            INSERT INTO tblChiTietDonDat
                                (MaDon, MaTB, DonGia, SoNgay, ThanhTien)
                            VALUES
                                (@MaDon, @MaTB, @DonGia, @SoNgay, @ThanhTien)";

                        foreach (DataRow r in dtChiTiet.Rows)
                        {
                            using (SqlCommand cmdCT = new SqlCommand(sqlCT, Functions.Conn, tran))
                            {
                                cmdCT.Parameters.Add("@MaDon", SqlDbType.NVarChar, 50).Value = maDon;
                                cmdCT.Parameters.Add("@MaTB", SqlDbType.NVarChar, 50).Value = r["MaTB"].ToString();
                                cmdCT.Parameters.Add("@DonGia", SqlDbType.Decimal).Value = Convert.ToDecimal(r["DonGia"]);
                                cmdCT.Parameters.Add("@SoNgay", SqlDbType.Int).Value = Convert.ToInt32(r["SoNgay"]);
                                cmdCT.Parameters.Add("@ThanhTien", SqlDbType.Decimal).Value = Convert.ToDecimal(r["ThanhTien"]);
                                cmdCT.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        MessageBox.Show("Lưu đơn đặt thuê thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoiForm();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu đơn đặt thuê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            string maDon = txtMadondat.Text.Trim();
            if (string.IsNullOrWhiteSpace(maDon))
            {
                MessageBox.Show("Vui lòng nhập Mã đơn đặt cần hủy.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMadondat.Focus();
                return;
            }

            if (MessageBox.Show($"Hủy đơn đặt [{maDon}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Functions.Connect();
                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdCT = new SqlCommand(
                            "DELETE FROM tblChiTietDonDat WHERE MaDon = @MaDon", Functions.Conn, tran))
                        {
                            cmdCT.Parameters.Add("@MaDon", SqlDbType.NVarChar, 50).Value = maDon;
                            cmdCT.ExecuteNonQuery();
                        }

                        int rowsDon;
                        using (SqlCommand cmdDon = new SqlCommand(
                            "DELETE FROM tblDonDatThue WHERE MaDon = @MaDon", Functions.Conn, tran))
                        {
                            cmdDon.Parameters.Add("@MaDon", SqlDbType.NVarChar, 50).Value = maDon;
                            rowsDon = cmdDon.ExecuteNonQuery();
                        }

                        if (rowsDon == 0)
                        {
                            tran.Rollback();
                            MessageBox.Show("Không tìm thấy mã đơn đặt cần hủy.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        tran.Commit();
                        MessageBox.Show("Đã hủy đơn đặt.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoiForm();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hủy đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LamMoiForm()
        {
            txtMadondat.Clear();
            txtTiencoc.Clear();
            txtDongia.Clear();
            mskNgaythue.Clear();
            mskNgaytra.Clear();

            _isLoadingCombo = true;
            cboKhachthue.SelectedIndex = -1;
            cboNhanvien.SelectedIndex = -1;
            cboThietbi.SelectedIndex = -1;
            _isLoadingCombo = false;

            KhoiTaoBangChiTiet();
            txtMadondat.Focus();
        }

        private bool TryLayKhoangThoiGian(out DateTime ngayThue, out DateTime ngayTra)
        {
            ngayThue = DateTime.MinValue;
            ngayTra = DateTime.MinValue;

            string[] formats = { "dd/MM/yyyy HH:mm", "dd/MM/yyyy H:mm", "dd/MM/yyyy" };
            bool okThue = DateTime.TryParseExact(mskNgaythue.Text.Trim(), formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayThue);
            bool okTra = DateTime.TryParseExact(mskNgaytra.Text.Trim(), formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayTra);

            if (!okThue || !okTra)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng Ngày thuê / Ngày trả (dd/MM/yyyy HH:mm).",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (ngayTra <= ngayThue)
            {
                MessageBox.Show("Ngày trả phải lớn hơn Ngày thuê.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
    }
}