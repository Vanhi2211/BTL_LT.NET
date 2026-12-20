using QLChoThueThietBi.Class;
using System;
using System.Collections.Generic;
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
        private bool _isLoadingGrid = false;

        private readonly string _currentRole;
        private readonly string _currentUserId;

        private static readonly HashSet<string> TrangThaiKhongDuocGiaHan = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Đã hủy", "Hủy", "Đã trả", "Hoàn tất"
        };

        public FrmLapDonDatThue()
            : this(SessionContext.CurrentRole, SessionContext.CurrentUserId)
        {
        }

        public FrmLapDonDatThue(string currentRole, string currentUserId)
        {
            _currentRole = string.IsNullOrWhiteSpace(currentRole) ? "Admin" : currentRole.Trim();
            _currentUserId = currentUserId ?? string.Empty;

            InitializeComponent();
            this.Load += FrmLapDonDatThue_Load;
        }

        private void FrmLapDonDatThue_Load(object sender, EventArgs e)
        {
            try
            {
                EnsureConnected();

                KhoiTaoBangChiTiet();
                LoadComboKhachThue();
                LoadComboNhanVien();
                LoadComboThietBi();
                CauHinhGridChiTiet();
                ApDungPhanQuyenUI();

                cboThietbi.SelectedIndexChanged -= cboThietBi_SelectedIndexChanged;
                cboThietbi.SelectedIndexChanged += cboThietBi_SelectedIndexChanged;

                dgvChitietthietbithue.CellClick -= dgvChitietthietbithue_CellClick;
                dgvChitietthietbithue.CellClick += dgvChitietthietbithue_CellClick;

                dgvChitietthietbithue.SelectionChanged -= dgvChitietthietbithue_SelectionChanged;
                dgvChitietthietbithue.SelectionChanged += dgvChitietthietbithue_SelectionChanged;

                LoadDanhSachDonDaLuu();
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi tải dữ liệu form", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu form: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static class SessionContext
        {
            public static string CurrentUserId { get; set; } = string.Empty;
            public static string CurrentRole { get; set; } = "Admin"; // Admin | NhanVienKho | NhanVienChoThue | KeToan
        }

        private void EnsureConnected()
        {
            Functions.Connect();
            if (Functions.Conn == null)
                throw new InvalidOperationException("Chưa khởi tạo được đối tượng kết nối SQL Server.");

            if (Functions.Conn.State != ConnectionState.Open)
                Functions.Conn.Open();
        }

        private bool CoQuyenNghiepVu(string actionName, out string lyDo)
        {
            string role = _currentRole.ToLowerInvariant();
            bool allowed = false;

            if (actionName == "VIEW")
            {
                allowed = role == "admin" || role == "nhanvienchothue" || role == "nhanvienkho" || role == "ketoan"
                    || role == "nhân viên cho thuê" || role == "nhân viên kho" || role == "kế toán";
            }
            else if (actionName == "WRITE" || actionName == "CANCEL" || actionName == "EXTEND")
            {
                allowed = role == "admin" || role == "nhanvienchothue" || role == "nhân viên cho thuê";
            }

            lyDo = allowed
                ? string.Empty
                : $"Vai trò [{_currentRole}] không có quyền thực hiện thao tác [{actionName}] trên đơn đặt thuê.";
            return allowed;
        }

        private void ApDungPhanQuyenUI()
        {
            bool canWrite = CoQuyenNghiepVu("WRITE", out _);
            btnThemvaodon.Enabled = canWrite;
            btnXoa.Enabled = canWrite;
            btnLuudondatthue.Enabled = canWrite;
            btnHuydondat.Enabled = canWrite;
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
            string sql = ColumnExists("tblThietBi", "TrangThai")
                ? "SELECT MaTB, TenTB, GiaThietBi, TrangThai FROM tblThietBi ORDER BY TenTB"
                : "SELECT MaTB, TenTB, GiaThietBi FROM tblThietBi ORDER BY TenTB";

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

        private bool ColumnExists(string tableName, string columnName, SqlTransaction tran = null)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = @TableName AND COLUMN_NAME = @ColumnName";

            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value = tableName;
                cmd.Parameters.Add("@ColumnName", SqlDbType.NVarChar, 128).Value = columnName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool TableExists(string tableName, SqlTransaction tran = null)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_NAME = @TableName";

            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
            {
                cmd.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value = tableName;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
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

            _isLoadingGrid = true;
            dgvChitietthietbithue.DataSource = dtChiTiet;
            _isLoadingGrid = false;
            CapNhatTongTienHienThi();
        }

        private void LoadDanhSachDonDaLuu()
        {
            bool hasTrangThaiDon = ColumnExists("tblDonDatThue", "TrangThai");
            string trangThaiSelect = hasTrangThaiDon ? ", d.TrangThai" : string.Empty;

            string sql = $@"
                SELECT d.MaDonDat, d.MaKH, d.MaNV, d.NgayThue, d.NgayTra, d.TienCoc{trangThaiSelect},
                       ct.MaTB, tb.TenTB, ct.GiaThietBi, ct.PhiTraTre
                FROM tblDonDatThue d
                LEFT JOIN tblChiTietThue ct ON d.MaDonDat = ct.MaDonDat
                LEFT JOIN tblThietBi tb ON ct.MaTB = tb.MaTB
                ORDER BY d.NgayThue DESC, d.MaDonDat DESC";

            using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                _isLoadingGrid = true;
                dgvChitietthietbithue.DataSource = dt;
                _isLoadingGrid = false;
            }
        }

        private void dgvChitietthietbithue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingGrid || e.RowIndex < 0)
                return;

            DoThongTinTuDongGrid(dgvChitietthietbithue.Rows[e.RowIndex]);
        }

        private void dgvChitietthietbithue_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoadingGrid || dgvChitietthietbithue.CurrentRow == null)
                return;

            DoThongTinTuDongGrid(dgvChitietthietbithue.CurrentRow);
        }

        private void DoThongTinTuDongGrid(DataGridViewRow row)
        {
            if (row == null || !(row.DataBoundItem is DataRowView drv))
                return;

            DataTable tbl = drv.Row.Table;

            if (ReferenceEquals(tbl, dtChiTiet))
            {
                SetComboValue(cboThietbi, drv["MaTB"]);
                if (drv["DonGia"] != DBNull.Value)
                {
                    txtDongia.Text = Convert.ToDecimal(drv["DonGia"]).ToString("N0", CultureInfo.InvariantCulture);
                }
                CapNhatTongTienHienThi();
                return;
            }

            if (tbl.Columns.Contains("MaDonDat"))
                txtMadondat.Text = drv["MaDonDat"]?.ToString() ?? string.Empty;

            if (tbl.Columns.Contains("MaKH"))
                SetComboValue(cboKhachthue, drv["MaKH"]);

            if (tbl.Columns.Contains("MaNV"))
                SetComboValue(cboNhanvien, drv["MaNV"]);

            if (tbl.Columns.Contains("NgayThue") && drv["NgayThue"] != DBNull.Value)
                mskNgaythue.Text = Convert.ToDateTime(drv["NgayThue"]).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            else
                mskNgaythue.Clear();

            if (tbl.Columns.Contains("NgayTra") && drv["NgayTra"] != DBNull.Value)
                mskNgaytra.Text = Convert.ToDateTime(drv["NgayTra"]).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            else
                mskNgaytra.Clear();

            if (tbl.Columns.Contains("TienCoc") && drv["TienCoc"] != DBNull.Value)
                txtTiencoc.Text = Convert.ToDecimal(drv["TienCoc"]).ToString("0.##", CultureInfo.InvariantCulture);
            else
                txtTiencoc.Clear();

            if (tbl.Columns.Contains("MaTB"))
                SetComboValue(cboThietbi, drv["MaTB"]);

            decimal gia = 0m;
            if (tbl.Columns.Contains("GiaThietBi") && drv["GiaThietBi"] != DBNull.Value)
            {
                gia = Convert.ToDecimal(drv["GiaThietBi"]);
                txtDongia.Text = gia.ToString("N0", CultureInfo.InvariantCulture);
            }
            else
            {
                txtDongia.Clear();
            }

            if (tbl.Columns.Contains("NgayThue") && tbl.Columns.Contains("NgayTra")
                && drv["NgayThue"] != DBNull.Value && drv["NgayTra"] != DBNull.Value)
            {
                DateTime nt = Convert.ToDateTime(drv["NgayThue"]);
                DateTime ng = Convert.ToDateTime(drv["NgayTra"]);
                int soNgay = Math.Max(1, (int)Math.Ceiling((ng - nt).TotalDays));
                txtTongtiendatthue.Text = (gia * soNgay).ToString("N0", CultureInfo.InvariantCulture);
            }
        }

        private void SetComboValue(ComboBox cbo, object value)
        {
            _isLoadingCombo = true;
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(value.ToString()))
                cbo.SelectedIndex = -1;
            else
                cbo.SelectedValue = value.ToString();
            _isLoadingCombo = false;
        }

        private decimal TinhTongTienDecimal()
        {
            decimal tong = 0m;
            foreach (DataRow r in dtChiTiet.Rows)
                tong += Convert.ToDecimal(r["ThanhTien"]);
            return tong;
        }

        private void CapNhatTongTienHienThi()
        {
            txtTongtiendatthue.Text = TinhTongTienDecimal().ToString("N0", CultureInfo.InvariantCulture);
        }

        private void cboThietBi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingCombo || cboThietbi.SelectedIndex < 0 || !(cboThietbi.SelectedItem is DataRowView drv))
            {
                if (!_isLoadingCombo)
                    txtDongia.Clear();
                return;
            }

            decimal gia = drv["GiaThietBi"] == DBNull.Value ? 0m : Convert.ToDecimal(drv["GiaThietBi"]);
            txtDongia.Text = gia.ToString("N0", CultureInfo.InvariantCulture);
        }

        private bool KiemTraThietBiHopLe(string maTB, SqlTransaction tran, out string lyDo)
        {
            lyDo = string.Empty;
            bool hasTrangThai = ColumnExists("tblThietBi", "TrangThai", tran);

            string sql = hasTrangThai
                ? "SELECT TrangThai FROM tblThietBi WHERE MaTB = @MaTB"
                : "SELECT COUNT(*) FROM tblThietBi WHERE MaTB = @MaTB";

            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
            {
                cmd.Parameters.Add("@MaTB", SqlDbType.NVarChar, 10).Value = maTB;
                object res = cmd.ExecuteScalar();
                if (res == null || res == DBNull.Value || (!hasTrangThai && Convert.ToInt32(res) == 0))
                {
                    lyDo = $"Không tìm thấy thiết bị [{maTB}].";
                    return false;
                }

                if (hasTrangThai)
                {
                    string tt = res.ToString().Trim().ToLowerInvariant();
                    if (tt == "ngừng sử dụng" || tt == "ngung su dung" || tt == "inactive"
                        || tt == "đang bàn giao" || tt == "dang ban giao" || tt == "đang thuê" || tt == "dang thue")
                    {
                        lyDo = $"Thiết bị [{maTB}] đang ở trạng thái [{res}], không thể lập đơn mới.";
                        return false;
                    }
                }
            }

            return true;
        }

        private bool CoTrungLich(string maTB, DateTime ngayThue, DateTime ngayTra, SqlTransaction tran = null, string excludeMaDon = null)
        {
            bool hasTrangThaiDon = ColumnExists("tblDonDatThue", "TrangThai", tran);
            string filterTrangThai = hasTrangThaiDon
                ? " AND ISNULL(d.TrangThai, N'') NOT IN (N'Đã hủy', N'Hủy', N'Đã trả', N'Hoàn tất')"
                : string.Empty;
            string filterDon = string.IsNullOrWhiteSpace(excludeMaDon)
                ? string.Empty
                : " AND d.MaDonDat <> @ExcludeMaDon";

            string sql = $@"
                SELECT COUNT(*)
                FROM tblChiTietThue ct
                INNER JOIN tblDonDatThue d ON ct.MaDonDat = d.MaDonDat
                WHERE ct.MaTB = @MaTB
                  AND d.NgayThue < @NgayTra
                  AND d.NgayTra > @NgayThue
                  {filterTrangThai}
                  {filterDon}";

            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
            {
                cmd.Parameters.Add("@MaTB", SqlDbType.NVarChar, 10).Value = maTB;
                cmd.Parameters.Add("@NgayThue", SqlDbType.DateTime).Value = ngayThue;
                cmd.Parameters.Add("@NgayTra", SqlDbType.DateTime).Value = ngayTra;
                if (!string.IsNullOrWhiteSpace(excludeMaDon))
                    cmd.Parameters.Add("@ExcludeMaDon", SqlDbType.NVarChar, 10).Value = excludeMaDon;

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool TonTaiMaDonDat(string maDonDat, SqlTransaction tran = null)
        {
            const string sql = "SELECT COUNT(*) FROM tblDonDatThue WHERE MaDonDat = @MaDonDat";
            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
            {
                cmd.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool DonDaCoBanGiaoHoacThanhToan(string maDonDat, SqlTransaction tran, out string lyDo)
        {
            lyDo = string.Empty;
            string[] tables = { "tblBanGiao", "BanGiao", "tblThanhToan", "ThanhToan" };

            foreach (string tbl in tables)
            {
                if (!TableExists(tbl, tran) || !ColumnExists(tbl, "MaDonDat", tran))
                    continue;

                string sql = $"SELECT COUNT(*) FROM [{tbl}] WHERE MaDonDat = @MaDonDat";
                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
                {
                    cmd.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    {
                        lyDo = $"Đơn [{maDonDat}] đã phát sinh chứng từ ở [{tbl}], không thể hủy.";
                        return true;
                    }
                }
            }

            return false;
        }

        private void btnKiemTraLichTrong_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("VIEW", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                EnsureConnected();
                string maTB = cboThietbi.SelectedValue.ToString();

                if (!KiemTraThietBiHopLe(maTB, null, out string lyDoTB))
                {
                    MessageBox.Show(lyDoTB, "Không khả dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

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
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi kiểm tra lịch", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra lịch: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khớp tên Designer cũ
        private void btnThemVaoDon_Click(object sender, EventArgs e) => btnThemvaodon_Click(sender, e);

        private void btnThemvaodon_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("WRITE", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboThietbi.SelectedValue == null || !(cboThietbi.SelectedItem is DataRowView drv))
            {
                MessageBox.Show("Vui lòng chọn thiết bị.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryLayKhoangThoiGian(out DateTime ngayThue, out DateTime ngayTra))
                return;

            string maTB = cboThietbi.SelectedValue.ToString();

            try
            {
                EnsureConnected();
                if (!KiemTraThietBiHopLe(maTB, null, out string lyDoTB))
                {
                    MessageBox.Show(lyDoTB, "Không khả dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi kiểm tra thiết bị", ex);
                return;
            }

            if (!decimal.TryParse(txtDongia.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal donGia)
                && !decimal.TryParse(txtDongia.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out donGia))
            {
                donGia = drv["GiaThietBi"] == DBNull.Value ? 0m : Convert.ToDecimal(drv["GiaThietBi"]);
            }

            if (donGia < 0m)
            {
                MessageBox.Show("Đơn giá thiết bị không hợp lệ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ReferenceEquals(dgvChitietthietbithue.DataSource, dtChiTiet))
            {
                _isLoadingGrid = true;
                dgvChitietthietbithue.DataSource = dtChiTiet;
                _isLoadingGrid = false;
            }

            int soNgay = Math.Max(1, (int)Math.Ceiling((ngayTra - ngayThue).TotalDays));
            decimal thanhTien = donGia * soNgay;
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
            if (!CoQuyenNghiepVu("WRITE", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ReferenceEquals(dgvChitietthietbithue.DataSource, dtChiTiet))
            {
                MessageBox.Show("Chỉ có thể xóa dòng trong giỏ thiết bị của đơn đang lập.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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

        // Khớp tên Designer cũ
        private void btnLuuDon_Click(object sender, EventArgs e) => btnLuudondatthue_Click(sender, e);

        private void btnLuudondatthue_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("WRITE", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDonDat = txtMadondat.Text.Trim();
            if (string.IsNullOrWhiteSpace(maDonDat) || maDonDat.Length > 10)
            {
                MessageBox.Show("Mã đơn đặt bắt buộc và tối đa 10 ký tự.", "Thông báo",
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
                if ((!decimal.TryParse(txtTiencoc.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out tienCoc)
                    && !decimal.TryParse(txtTiencoc.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out tienCoc))
                    || tienCoc < 0m)
                {
                    MessageBox.Show("Tiền cọc không hợp lệ.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTiencoc.Focus();
                    return;
                }
            }

            try
            {
                EnsureConnected();
                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    try
                    {
                        if (TonTaiMaDonDat(maDonDat, tran))
                        {
                            tran.Rollback();
                            MessageBox.Show($"Mã đơn đặt [{maDonDat}] đã tồn tại.", "Cảnh báo trùng mã",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        foreach (DataRow r in dtChiTiet.Rows)
                        {
                            string maTB = r["MaTB"].ToString();
                            if (!KiemTraThietBiHopLe(maTB, tran, out string lyDoTB))
                            {
                                tran.Rollback();
                                MessageBox.Show(lyDoTB, "Không khả dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            if (CoTrungLich(maTB, ngayThue, ngayTra, tran))
                            {
                                tran.Rollback();
                                MessageBox.Show($"Thiết bị [{maTB}] đã bị trùng lịch trong khoảng thời gian đã chọn.",
                                    "Trùng lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        bool hasTrangThaiDon = ColumnExists("tblDonDatThue", "TrangThai", tran);
                        string sqlDon = hasTrangThaiDon
                            ? @"INSERT INTO tblDonDatThue (MaDonDat, MaKH, MaNV, NgayThue, NgayTra, TienCoc, TrangThai)
                                VALUES (@MaDonDat, @MaKH, @MaNV, @NgayThue, @NgayTra, @TienCoc, @TrangThai)"
                            : @"INSERT INTO tblDonDatThue (MaDonDat, MaKH, MaNV, NgayThue, NgayTra, TienCoc)
                                VALUES (@MaDonDat, @MaKH, @MaNV, @NgayThue, @NgayTra, @TienCoc)";

                        using (SqlCommand cmdDon = new SqlCommand(sqlDon, Functions.Conn, tran))
                        {
                            cmdDon.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                            cmdDon.Parameters.Add("@MaKH", SqlDbType.NVarChar, 10).Value = cboKhachthue.SelectedValue.ToString();
                            cmdDon.Parameters.Add("@MaNV", SqlDbType.NVarChar, 10).Value = cboNhanvien.SelectedValue.ToString();
                            cmdDon.Parameters.Add("@NgayThue", SqlDbType.DateTime).Value = ngayThue;
                            cmdDon.Parameters.Add("@NgayTra", SqlDbType.DateTime).Value = ngayTra;

                            SqlParameter pCoc = cmdDon.Parameters.Add("@TienCoc", SqlDbType.Decimal);
                            pCoc.Precision = 18;
                            pCoc.Scale = 2;
                            pCoc.Value = tienCoc;

                            if (hasTrangThaiDon)
                                cmdDon.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = "Đã đặt";

                            cmdDon.ExecuteNonQuery();
                        }

                        const string sqlCT = @"
                            INSERT INTO tblChiTietThue (MaDonDat, MaTB, GiaThietBi, PhiTraTre)
                            VALUES (@MaDonDat, @MaTB, @GiaThietBi, @PhiTraTre)";

                        foreach (DataRow r in dtChiTiet.Rows)
                        {
                            using (SqlCommand cmdCT = new SqlCommand(sqlCT, Functions.Conn, tran))
                            {
                                cmdCT.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                                cmdCT.Parameters.Add("@MaTB", SqlDbType.NVarChar, 10).Value = r["MaTB"].ToString();

                                SqlParameter pGia = cmdCT.Parameters.Add("@GiaThietBi", SqlDbType.Decimal);
                                pGia.Precision = 18;
                                pGia.Scale = 2;
                                pGia.Value = Convert.ToDecimal(r["DonGia"]);

                                SqlParameter pPhi = cmdCT.Parameters.Add("@PhiTraTre", SqlDbType.Decimal);
                                pPhi.Precision = 18;
                                pPhi.Scale = 2;
                                pPhi.Value = DBNull.Value;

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
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi lưu đơn đặt thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu đơn đặt thuê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Khớp tên Designer cũ
        private void btnHuyDon_Click(object sender, EventArgs e) => btnHuydondat_Click(sender, e);

        private void btnHuydondat_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("CANCEL", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDonDat = txtMadondat.Text.Trim();
            if (string.IsNullOrWhiteSpace(maDonDat))
            {
                MessageBox.Show("Vui lòng nhập Mã đơn đặt cần hủy.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMadondat.Focus();
                return;
            }

            if (MessageBox.Show($"Hủy đơn đặt [{maDonDat}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                EnsureConnected();
                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    try
                    {
                        if (!TonTaiMaDonDat(maDonDat, tran))
                        {
                            tran.Rollback();
                            MessageBox.Show("Không tìm thấy mã đơn đặt cần hủy.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        if (DonDaCoBanGiaoHoacThanhToan(maDonDat, tran, out string lyDoChan))
                        {
                            tran.Rollback();
                            MessageBox.Show(lyDoChan, "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        bool hasTrangThai = ColumnExists("tblDonDatThue", "TrangThai", tran);
                        if (hasTrangThai)
                        {
                            string trangThaiHienTai = "Đã đặt";
                            using (SqlCommand cmdTT = new SqlCommand(
                                "SELECT ISNULL(TrangThai, N'Đã đặt') FROM tblDonDatThue WHERE MaDonDat = @MaDonDat",
                                Functions.Conn, tran))
                            {
                                cmdTT.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                                trangThaiHienTai = cmdTT.ExecuteScalar()?.ToString() ?? "Đã đặt";
                            }

                            if (string.Equals(trangThaiHienTai.Trim(), "Đã hủy", StringComparison.OrdinalIgnoreCase))
                            {
                                tran.Rollback();
                                MessageBox.Show("Đơn đặt thuê đã ở trạng thái [Đã hủy].", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            if (TrangThaiKhongDuocGiaHan.Contains(trangThaiHienTai.Trim()))
                            {
                                tran.Rollback();
                                MessageBox.Show($"Đơn ở trạng thái [{trangThaiHienTai}] không thể hủy.", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            using (SqlCommand cmdUpd = new SqlCommand(
                                "UPDATE tblDonDatThue SET TrangThai = N'Đã hủy' WHERE MaDonDat = @MaDonDat",
                                Functions.Conn, tran))
                            {
                                cmdUpd.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                                cmdUpd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (SqlCommand cmdCT = new SqlCommand(
                                "DELETE FROM tblChiTietThue WHERE MaDonDat = @MaDonDat", Functions.Conn, tran))
                            {
                                cmdCT.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                                cmdCT.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdDon = new SqlCommand(
                                "DELETE FROM tblDonDatThue WHERE MaDonDat = @MaDonDat", Functions.Conn, tran))
                            {
                                cmdDon.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                                cmdDon.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        MessageBox.Show("Đã hủy đơn đặt.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoiForm();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi hủy đơn", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hủy đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public bool GiaHanDonDat(string maDonDat, DateTime ngayTraMoi)
        {
            if (!CoQuyenNghiepVu("EXTEND", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                EnsureConnected();
                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    try
                    {
                        DateTime ngayThue;
                        DateTime ngayTraCu;
                        string trangThai = "Đã đặt";

                        bool hasTrangThai = ColumnExists("tblDonDatThue", "TrangThai", tran);
                        string sqlGet = hasTrangThai
                            ? "SELECT NgayThue, NgayTra, ISNULL(TrangThai, N'Đã đặt') FROM tblDonDatThue WHERE MaDonDat = @MaDonDat"
                            : "SELECT NgayThue, NgayTra, N'Đã đặt' FROM tblDonDatThue WHERE MaDonDat = @MaDonDat";

                        using (SqlCommand cmdGet = new SqlCommand(sqlGet, Functions.Conn, tran))
                        {
                            cmdGet.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                            using (SqlDataReader rd = cmdGet.ExecuteReader())
                            {
                                if (!rd.Read())
                                {
                                    tran.Rollback();
                                    MessageBox.Show("Không tìm thấy đơn đặt thuê.", "Thông báo",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    return false;
                                }
                                ngayThue = Convert.ToDateTime(rd[0]);
                                ngayTraCu = Convert.ToDateTime(rd[1]);
                                trangThai = rd[2].ToString().Trim();
                            }
                        }

                        if (TrangThaiKhongDuocGiaHan.Contains(trangThai))
                        {
                            tran.Rollback();
                            MessageBox.Show($"Đơn ở trạng thái [{trangThai}] không thể gia hạn.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }

                        if (ngayTraMoi <= ngayTraCu || ngayTraMoi <= ngayThue)
                        {
                            tran.Rollback();
                            MessageBox.Show("Ngày trả mới phải lớn hơn ngày trả hiện tại.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }

                        List<string> dsMaTB = new List<string>();
                        using (SqlCommand cmdTB = new SqlCommand(
                            "SELECT MaTB FROM tblChiTietThue WHERE MaDonDat = @MaDonDat", Functions.Conn, tran))
                        {
                            cmdTB.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                            using (SqlDataReader rd = cmdTB.ExecuteReader())
                            {
                                while (rd.Read())
                                    dsMaTB.Add(rd.GetString(0));
                            }
                        }

                        foreach (string maTB in dsMaTB)
                        {
                            if (CoTrungLich(maTB, ngayTraCu, ngayTraMoi, tran, maDonDat))
                            {
                                tran.Rollback();
                                MessageBox.Show($"Thiết bị [{maTB}] bị trùng lịch trong khoảng gia hạn.",
                                    "Trùng lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return false;
                            }
                        }

                        using (SqlCommand cmdUpd = new SqlCommand(
                            "UPDATE tblDonDatThue SET NgayTra = @NgayTraMoi WHERE MaDonDat = @MaDonDat",
                            Functions.Conn, tran))
                        {
                            cmdUpd.Parameters.Add("@NgayTraMoi", SqlDbType.DateTime).Value = ngayTraMoi;
                            cmdUpd.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                            cmdUpd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        MessageBox.Show("Gia hạn đơn đặt thuê thành công.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LamMoiForm();
                        return true;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi gia hạn đơn", ex);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gia hạn đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void HienThiLoiSql(string tieuDe, SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show($"{tieuDe}: Dữ liệu bị trùng khóa chính hoặc khóa duy nhất.",
                    "Cảnh báo trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ex.Number == 547)
            {
                MessageBox.Show($"{tieuDe}: Vi phạm ràng buộc khóa ngoại hoặc dữ liệu liên quan.",
                    "Cảnh báo ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"{tieuDe} (SQL #{ex.Number}): {ex.Message}", "Lỗi CSDL",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            dtChiTiet.Clear();
            CapNhatTongTienHienThi();
            LoadDanhSachDonDaLuu();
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