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

        // Các trạng thái thiết bị không được phép lập đơn mới
        private static readonly HashSet<string> TrangThaiThietBiKhongKhaDung = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Ngừng sử dụng", "Ngung su dung", "Inactive",
            "Đang bàn giao", "Dang ban giao",
            "Đang thuê", "Dang thue",
            "Hỏng", "Bảo trì"
        };

        public FrmLapDonDatThue()
        {
            InitializeComponent();
            this.Load += FrmLapDonDatThue_Load;
        }

        private void FrmLapDonDatThue_Load(object sender, EventArgs e)
        {
            try
            {
                EnsureConnected();

                KhoiTaoBangChiTiet();
                CapNhatKhoaControl();
                SinhMaDonDatTuDong();
                LoadComboNhanVien();
                LoadComboThietBi();
                CauHinhGridChiTiet();
                ApDungPhanQuyenUI();

                // Đăng ký sự kiện (hủy đăng ký trước để tránh chạy lặp)
                cboThietbi.SelectedIndexChanged -= cboThietBi_SelectedIndexChanged;
                cboThietbi.SelectedIndexChanged += cboThietBi_SelectedIndexChanged;

                mskNgaythue.TextChanged -= NgayThueTra_Changed;
                mskNgaythue.TextChanged += NgayThueTra_Changed;
                mskNgaytra.TextChanged -= NgayThueTra_Changed;
                mskNgaytra.TextChanged += NgayThueTra_Changed;

                DataGridView grid = LayGridChiTiet();
                if (grid != null)
                {
                    grid.CellClick -= dgvChitietthietbithue_CellClick;
                    grid.CellClick += dgvChitietthietbithue_CellClick;

                    grid.SelectionChanged -= dgvChitietthietbithue_SelectionChanged;
                    grid.SelectionChanged += dgvChitietthietbithue_SelectionChanged;
                }

                // Mặc định đổ danh sách thiết bị từ tblThietBi vào bảng
                LoadDanhSachThietBiVaoGrid();
                CapNhatTongTienHienThi();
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

        #region 1. Khởi tạo, cấu hình giao diện & phân quyền

        private DataGridView LayGridChiTiet()
        {
            Control[] found = this.Controls.Find("dgvChiTietThietBiThue", true);
            if (found.Length > 0 && found[0] is DataGridView dgvNew)
                return dgvNew;

            return dgvChitietthietbithue;
        }

        private void CapNhatKhoaControl()
        {
            txtMadondat.ReadOnly = true;
            txtDongia.ReadOnly = true;
            txtTongtiendatthue.ReadOnly = true;
            txtKhachthue.ReadOnly = false;
        }

        private void CauHinhGridChiTiet()
        {
            DataGridView grid = LayGridChiTiet();
            if (grid == null) return;

            grid.AutoGenerateColumns = true;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;

            grid.ScrollBars = ScrollBars.Both;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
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
            string vaiTro = (Phiendangnhap.VaiTro ?? string.Empty).Trim();
            bool allowed = false;

            if (actionName == "VIEW")
            {
                allowed = Phanquyen.Admin()
                    || Phanquyen.Nhanvienchothue()
                    || Phanquyen.Nhanvienkho()
                    || Phanquyen.Ketoan()
                    || string.IsNullOrEmpty(vaiTro);
            }
            else if (actionName == "WRITE" || actionName == "CANCEL")
            {
                allowed = Phanquyen.Admin() || Phanquyen.Nhanvienchothue();
            }

            lyDo = allowed
                ? string.Empty
                : $"Vai trò [{(string.IsNullOrEmpty(vaiTro) ? "Chưa xác định" : vaiTro)}] không có quyền thực hiện thao tác [{actionName}] trên đơn đặt thuê.";
            return allowed;
        }

        private void ApDungPhanQuyenUI()
        {
            bool canWrite = CoQuyenNghiepVu("WRITE", out _);
            btnThemvaodon.Enabled = canWrite;
            btnLuudondatthue.Enabled = canWrite;
            btnHuydondat.Enabled = canWrite;
        }

        #endregion

        #region 2. Nạp dữ liệu & sinh mã đơn tự động

        private void SinhMaDonDatTuDong()
        {
            try
            {
                EnsureConnected();
                const string sqlCount = "SELECT COUNT(*) FROM tblDonDatThue";
                int soLuong = 0;
                using (SqlCommand cmd = new SqlCommand(sqlCount, Functions.Conn))
                {
                    soLuong = Convert.ToInt32(cmd.ExecuteScalar());
                }

                int stt = soLuong + 1;
                string maCandidate;
                do
                {
                    maCandidate = "DD" + stt.ToString("00", CultureInfo.InvariantCulture);
                    stt++;
                } while (TonTaiMaDonDat(maCandidate));

                txtMadondat.Text = maCandidate;
            }
            catch
            {
                if (string.IsNullOrWhiteSpace(txtMadondat.Text))
                    txtMadondat.Text = "DD01";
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

                if (!string.IsNullOrWhiteSpace(Phiendangnhap.MaNV))
                    SetComboValue(cboNhanvien, Phiendangnhap.MaNV);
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

        private void LoadDanhSachThietBiVaoGrid()
        {
            DataGridView grid = LayGridChiTiet();
            if (grid == null) return;

            const string sql = @"
                SELECT
                    tb.MaTB,
                    tb.TenTB,
                    tb.MaNhom,
                    tb.GiaThietBi,
                    tb.PhiTraTre,
                    tb.PhiHuHong,
                    tb.TinhTrang,
                    tb.MoTa,
                    lich.MaDonDat,
                    lich.NgayThue,
                    lich.NgayTra
                FROM tblThietBi tb
                OUTER APPLY (
                    SELECT TOP 1
                        d.MaDonDat,
                        d.NgayThue,
                        d.NgayTra
                    FROM tblChiTietThue ct
                    INNER JOIN tblDonDatThue d ON ct.MaDonDat = d.MaDonDat
                    WHERE ct.MaTB = tb.MaTB
                    ORDER BY d.NgayThue DESC
                ) lich
                ORDER BY tb.TenTB";

            using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                _isLoadingGrid = true;
                grid.DataSource = dt;
                _isLoadingGrid = false;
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
            CapNhatTongTienHienThi();
        }

        #endregion

        #region 3. Tương tác lưới, chọn thiết bị & tính tổng tiền

        private void dgvChitietthietbithue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView grid = LayGridChiTiet();
            if (_isLoadingGrid || grid == null || e.RowIndex < 0)
                return;

            DoThongTinTuDongGrid(grid.Rows[e.RowIndex]);
        }

        private void dgvChitietthietbithue_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView grid = LayGridChiTiet();
            if (_isLoadingGrid || grid == null || grid.CurrentRow == null)
                return;

            DoThongTinTuDongGrid(grid.CurrentRow);
        }

        private void DoThongTinTuDongGrid(DataGridViewRow row)
        {
            if (row == null || !(row.DataBoundItem is DataRowView drv))
                return;

            DataTable tbl = drv.Row.Table;

            if (tbl.Columns.Contains("MaTB"))
                SetComboValue(cboThietbi, drv["MaTB"]);

            if (ReferenceEquals(tbl, dtChiTiet))
            {
                if (drv["DonGia"] != DBNull.Value)
                    txtDongia.Text = Convert.ToDecimal(drv["DonGia"]).ToString("N0", CultureInfo.InvariantCulture);
            }
            else if (tbl.Columns.Contains("GiaThietBi") && drv["GiaThietBi"] != DBNull.Value)
            {
                txtDongia.Text = Convert.ToDecimal(drv["GiaThietBi"]).ToString("N0", CultureInfo.InvariantCulture);
            }
            else
            {
                txtDongia.Clear();
            }

            CapNhatTongTienHienThi();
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

        private void cboThietBi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingCombo || cboThietbi.SelectedIndex < 0 || !(cboThietbi.SelectedItem is DataRowView drv))
            {
                if (!_isLoadingCombo)
                    txtDongia.Clear();
                CapNhatTongTienHienThi();
                return;
            }

            decimal gia = drv["GiaThietBi"] == DBNull.Value ? 0m : Convert.ToDecimal(drv["GiaThietBi"]);
            txtDongia.Text = gia.ToString("N0", CultureInfo.InvariantCulture);
            CapNhatTongTienHienThi();
        }

        private void NgayThueTra_Changed(object sender, EventArgs e)
        {
            CapNhatTongTienHienThi();
        }

        private decimal TinhTongTienDecimal()
        {
            if (dtChiTiet.Rows.Count > 0)
            {
                decimal tong = 0m;
                foreach (DataRow r in dtChiTiet.Rows)
                    tong += Convert.ToDecimal(r["ThanhTien"]);
                return tong;
            }

            if (TryParseDecimal(txtDongia.Text, out decimal donGia))
            {
                int soNgay = TryLayKhoangThoiGian(out DateTime nt, out DateTime ng, silent: true)
                    ? Math.Max(1, (int)Math.Ceiling((ng - nt).TotalDays))
                    : 1;
                return donGia * soNgay;
            }

            return 0m;
        }

        private void CapNhatTongTienHienThi()
        {
            txtTongtiendatthue.Text = TinhTongTienDecimal().ToString("N0", CultureInfo.InvariantCulture);
        }

        #endregion

        #region 4. Kiểm tra ràng buộc CSDL & nghiệp vụ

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
                    string tt = res.ToString().Trim();
                    if (TrangThaiThietBiKhongKhaDung.Contains(tt))
                    {
                        lyDo = "Thiết bị đã có người thuê, vui lòng chọn thiết bị khác";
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

        #endregion

        #region 5. Sự kiện các nút nghiệp vụ

        private void btnKiemTraLichTrong_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("VIEW", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboThietbi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần kiểm tra lịch.", "Thông báo",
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
                    MessageBox.Show("Thiết bị đã có người thuê, vui lòng chọn thiết bị khác",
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

        // Nút bổ sung: Kiểm tra tình trạng thuê (thay cho khái niệm tồn kho)
        private void btnKiemTraTinhTrangThue_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("VIEW", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboThietbi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần kiểm tra tình trạng thuê.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryLayKhoangThoiGian(out DateTime ngayThue, out DateTime ngayTra))
                return;

            try
            {
                EnsureConnected();
                string maTB = cboThietbi.SelectedValue.ToString();

                if (!KiemTraThietBiHopLe(maTB, null, out _) || CoTrungLich(maTB, ngayThue, ngayTra))
                {
                    MessageBox.Show("Thiết bị đã có người thuê, vui lòng chọn thiết bị khác",
                        "Tình trạng thuê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Thiết bị sẵn sàng cho thuê trong khung thời gian này.",
                    "Sẵn sàng cho thuê", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi kiểm tra tình trạng thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra tình trạng thuê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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

                if (CoTrungLich(maTB, ngayThue, ngayTra))
                {
                    MessageBox.Show("Thiết bị đã có người thuê, vui lòng chọn thiết bị khác",
                        "Trùng lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi kiểm tra thiết bị", ex);
                return;
            }

            if (!TryParseDecimal(txtDongia.Text, out decimal donGia))
            {
                donGia = drv["GiaThietBi"] == DBNull.Value ? 0m : Convert.ToDecimal(drv["GiaThietBi"]);
            }

            if (donGia < 0m)
            {
                MessageBox.Show("Đơn giá thiết bị không hợp lệ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridView grid = LayGridChiTiet();
            if (grid != null && !ReferenceEquals(grid.DataSource, dtChiTiet))
            {
                _isLoadingGrid = true;
                grid.DataSource = dtChiTiet;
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
                SinhMaDonDatTuDong();
                maDonDat = txtMadondat.Text.Trim();
            }

            string tenKhachThue = txtKhachthue.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenKhachThue))
            {
                MessageBox.Show("Vui lòng nhập tên Khách thuê.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKhachthue.Focus();
                return;
            }

            if (cboNhanvien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Nhân viên phụ trách.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Đơn đặt thuê chưa có thiết bị nào. Vui lòng bấm [Thêm vào đơn] trước khi lưu.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryLayKhoangThoiGian(out DateTime ngayThue, out DateTime ngayTra))
                return;

            decimal tienCoc = 0m;
            if (!string.IsNullOrWhiteSpace(txtTiencoc.Text))
            {
                if (!TryParseDecimal(txtTiencoc.Text, out tienCoc) || tienCoc < 0m)
                {
                    MessageBox.Show("Tiền cọc không hợp lệ (phải >= 0).", "Thông báo",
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
                            SinhMaDonDatTuDong();
                            MessageBox.Show($"Mã đơn cũ bị trùng, hệ thống đã cấp mã mới [{txtMadondat.Text}]. Vui lòng bấm Lưu lại.",
                                "Cập nhật mã đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                                MessageBox.Show("Thiết bị đã có người thuê, vui lòng chọn thiết bị khác",
                                    "Trùng lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        bool hasTrangThaiDon = ColumnExists("tblDonDatThue", "TrangThai", tran);
                        bool hasKhachThueCol = ColumnExists("tblDonDatThue", "KhachThue", tran);

                        string sqlDon = hasKhachThueCol
                            ? (hasTrangThaiDon
                                ? @"INSERT INTO tblDonDatThue (MaDonDat, KhachThue, MaNV, NgayThue, NgayTra, TienCoc, TrangThai)
                                    VALUES (@MaDonDat, @KhachThue, @MaNV, @NgayThue, @NgayTra, @TienCoc, @TrangThai)"
                                : @"INSERT INTO tblDonDatThue (MaDonDat, KhachThue, MaNV, NgayThue, NgayTra, TienCoc)
                                    VALUES (@MaDonDat, @KhachThue, @MaNV, @NgayThue, @NgayTra, @TienCoc)")
                            : (hasTrangThaiDon
                                ? @"INSERT INTO tblDonDatThue (MaDonDat, MaKH, MaNV, NgayThue, NgayTra, TienCoc, TrangThai)
                                    VALUES (@MaDonDat, @MaKH, @MaNV, @NgayThue, @NgayTra, @TienCoc, @TrangThai)"
                                : @"INSERT INTO tblDonDatThue (MaDonDat, MaKH, MaNV, NgayThue, NgayTra, TienCoc)
                                    VALUES (@MaDonDat, @MaKH, @MaNV, @NgayThue, @NgayTra, @TienCoc)");

                        using (SqlCommand cmdDon = new SqlCommand(sqlDon, Functions.Conn, tran))
                        {
                            cmdDon.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                            if (hasKhachThueCol)
                                cmdDon.Parameters.Add("@KhachThue", SqlDbType.NVarChar, 150).Value = tenKhachThue;
                            else
                                cmdDon.Parameters.Add("@MaKH", SqlDbType.NVarChar, 10).Value = tenKhachThue.Substring(0, Math.Min(10, tenKhachThue.Length));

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
                                pPhi.Value = 0m;

                                cmdCT.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        MessageBox.Show($"Lưu đơn đặt thuê [{maDonDat}] thành công.", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        KhoiTaoBangChiTiet();
                        SinhMaDonDatTuDong();
                        LoadDanhSachThietBiVaoGrid();
                    }
                    catch
                    {
                        tran.Rollback();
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
                MessageBox.Show("Vui lòng chọn mã đơn đặt cần hủy.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn hủy đơn đặt [{maDonDat}]?",
                "Xác nhận hủy đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                EnsureConnected();
                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    if (!TonTaiMaDonDat(maDonDat, tran))
                    {
                        tran.Rollback();
                        MessageBox.Show($"Không tìm thấy đơn đặt [{maDonDat}].", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (DonDaCoBanGiaoHoacThanhToan(maDonDat, tran, out string lyDoCT))
                    {
                        tran.Rollback();
                        MessageBox.Show(lyDoCT, "Không thể hủy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (ColumnExists("tblDonDatThue", "TrangThai", tran))
                    {
                        const string sqlUpd = "UPDATE tblDonDatThue SET TrangThai = N'Đã hủy' WHERE MaDonDat = @MaDonDat";
                        using (SqlCommand cmd = new SqlCommand(sqlUpd, Functions.Conn, tran))
                        {
                            cmd.Parameters.Add("@MaDonDat", SqlDbType.NVarChar, 10).Value = maDonDat;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    MessageBox.Show($"Đã hủy đơn đặt thuê [{maDonDat}].", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    SinhMaDonDatTuDong();
                    LoadDanhSachThietBiVaoGrid();
                }
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi hủy đơn đặt thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hủy đơn đặt thuê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            txtKhachthue.Clear();
            txtTiencoc.Clear();
            txtDongia.Clear();
            mskNgaythue.Clear();
            mskNgaytra.Clear();
            cboNhanvien.SelectedIndex = -1;
            cboThietbi.SelectedIndex = -1;

            KhoiTaoBangChiTiet();
            SinhMaDonDatTuDong();
            LoadDanhSachThietBiVaoGrid();
        }

        private void btnDong_Click(object sender, EventArgs e) => Close();

        #endregion

        #region 6. Tiện ích kiểm tra định dạng & báo lỗi SQL

        private bool TryParseDecimal(string input, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string s = input.Trim();
            return decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out value)
                || decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out value);
        }

        private bool TryLayKhoangThoiGian(out DateTime ngayThue, out DateTime ngayTra, bool silent = false)
        {
            ngayThue = DateTime.MinValue;
            ngayTra = DateTime.MinValue;

            string[] formats = { "dd/MM/yyyy HH:mm", "dd/MM/yyyy", "yyyy-MM-dd HH:mm", "yyyy-MM-dd" };
            bool okThue = DateTime.TryParseExact(mskNgaythue.Text.Trim(), formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayThue)
                || DateTime.TryParse(mskNgaythue.Text.Trim(), out ngayThue);

            bool okTra = DateTime.TryParseExact(mskNgaytra.Text.Trim(), formats,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out ngayTra)
                || DateTime.TryParse(mskNgaytra.Text.Trim(), out ngayTra);

            if (!okThue || !okTra)
            {
                if (!silent)
                    MessageBox.Show("Ngày thuê / ngày trả không đúng định dạng (ví dụ: dd/MM/yyyy HH:mm).",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (ngayTra < ngayThue)
            {
                if (!silent)
                    MessageBox.Show("Ngày trả không được nhỏ hơn ngày thuê.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void HienThiLoiSql(string tieuDe, SqlException ex)
        {
            MessageBox.Show($"{tieuDe} (SQL #{ex.Number}): {ex.Message}",
                "Lỗi SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}