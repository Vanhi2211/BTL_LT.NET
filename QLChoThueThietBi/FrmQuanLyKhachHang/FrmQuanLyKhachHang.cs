using QLChoThueThietBi.Class;
using QLChoThueThietBi.FrmLapDonDatThue;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QLChoThueThietBi.FrmQuanLyKhachHang
{
    public partial class FrmQuanLyKhachHang : Form
    {
        private readonly string _currentRole;
        private readonly string _currentUserId;
        private bool _isBindingGrid = false;
        private readonly DataTable dtKhachTam = new DataTable();
        public FrmQuanLyKhachHang()
            : this(
                string.IsNullOrWhiteSpace(Phiendangnhap.VaiTro) ? "Admin" : Phiendangnhap.VaiTro,
                Phiendangnhap.MaNV ?? string.Empty)
        {
        }

        public FrmQuanLyKhachHang(string currentRole, string currentUserId)
        {
            _currentRole = string.IsNullOrWhiteSpace(currentRole) ? "Admin" : currentRole.Trim();
            _currentUserId = currentUserId ?? string.Empty;

            InitializeComponent();

            this.Load -= FrmQuanLyKhachHang_Load;
            this.Load += FrmQuanLyKhachHang_Load;

            dgvDanhsachkhachthue.CellClick -= dgvDanhsachkhachthue_CellClick;
            dgvDanhsachkhachthue.CellClick += dgvDanhsachkhachthue_CellClick;

            dgvDanhsachkhachthue.CellContentClick -= dgvDanhsachkhachthue_CellClick;
            dgvDanhsachkhachthue.CellContentClick += dgvDanhsachkhachthue_CellClick;

            dgvDanhsachkhachthue.SelectionChanged -= dgvDanhsachkhachthue_SelectionChanged;
            dgvDanhsachkhachthue.SelectionChanged += dgvDanhsachkhachthue_SelectionChanged;
        }

        private void FrmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                EnsureConnected();
                CauHinhDataGridView();
                ApDungPhanQuyenUI();
                LoadKhachThue();
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi khởi tạo form khách thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            else if (actionName == "WRITE" || actionName == "DELETE")
            {
                allowed = role == "admin" || role == "nhanvienchothue" || role == "nhân viên cho thuê";
            }

            lyDo = allowed
                ? string.Empty
                : $"Vai trò [{_currentRole}] không có quyền thực hiện [{actionName}] trên danh mục khách thuê.";
            return allowed;
        }

        private void ApDungPhanQuyenUI()
        {
            bool canWrite = CoQuyenNghiepVu("WRITE", out _);
            bool canDelete = CoQuyenNghiepVu("DELETE", out _);

            btnThem.Enabled = canWrite;
            btnSua.Enabled = canWrite;
            btnXoa.Enabled = canDelete;
        }

        private void CauHinhDataGridView()
        {
            dgvDanhsachkhachthue.AutoGenerateColumns = true;
            dgvDanhsachkhachthue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhsachkhachthue.MultiSelect = false;
            dgvDanhsachkhachthue.ReadOnly = true;
            dgvDanhsachkhachthue.AllowUserToAddRows = false;
            dgvDanhsachkhachthue.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void LoadKhachThue(string keyword = "")
        {
            if (!CoQuyenNghiepVu("VIEW", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                EnsureConnected();
                string sql = "SELECT MaKH, TenKH, SoDienThoai, CCCD, DiaChi FROM tblKhachThue";

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += " WHERE MaKH LIKE @kw OR TenKH LIKE @kw OR SoDienThoai LIKE @kw OR CCCD LIKE @kw OR DiaChi LIKE @kw";
                }

                sql += " ORDER BY MaKH";

                using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        da.SelectCommand.Parameters.Add("@kw", SqlDbType.NVarChar, 100).Value = "%" + keyword.Trim() + "%";
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    _isBindingGrid = true;
                    dgvDanhsachkhachthue.DataSource = dt;
                    _isBindingGrid = false;
                }
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi tải danh sách khách thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string LayGiaTriAnToan(DataGridViewRow row, string tenCot, int indexFallback)
        {
            if (row == null || row.IsNewRow) return string.Empty;

            object val = null;
            if (dgvDanhsachkhachthue.Columns.Contains(tenCot))
            {
                val = row.Cells[tenCot].Value;
            }
            else if (indexFallback >= 0 && indexFallback < row.Cells.Count)
            {
                val = row.Cells[indexFallback].Value;
            }

            return (val == null || val == DBNull.Value) ? string.Empty : val.ToString().Trim();
        }

        private void GanDongLenInputs(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow) return;

            txtMaKH.Text = LayGiaTriAnToan(row, "MaKH", 0);
            txtTenkhachthue.Text = LayGiaTriAnToan(row, "TenKH", 1);
            txtSDT.Text = LayGiaTriAnToan(row, "SoDienThoai", 2);
            txtCCCD.Text = LayGiaTriAnToan(row, "CCCD", 3);
            txtDiachi.Text = LayGiaTriAnToan(row, "DiaChi", 4);
            txtMaKH.ReadOnly = true;
        }

        private void dgvDanhsachkhachthue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isBindingGrid || e.RowIndex < 0) return;
            GanDongLenInputs(dgvDanhsachkhachthue.Rows[e.RowIndex]);
        }

        private void dgvDanhsachkhachthue_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid) return;
            if (dgvDanhsachkhachthue.CurrentRow != null && !dgvDanhsachkhachthue.CurrentRow.IsNewRow)
            {
                GanDongLenInputs(dgvDanhsachkhachthue.CurrentRow);
            }
        }

        private void ResetInputs()
        {
            txtMaKH.Clear();
            txtTenkhachthue.Clear();
            txtSDT.Clear();
            txtCCCD.Clear();
            txtDiachi.Clear();
            txtTimkiem.Clear();
            txtMaKH.ReadOnly = false;
            txtMaKH.Focus();
        }

        private bool KiemTraDuLieuKhachHang(string maKH, string tenKH, string sdt, string cccd, bool isCreate)
        {
            if (string.IsNullOrWhiteSpace(maKH) || maKH.Length > 10)
            {
                MessageBox.Show("Mã khách hàng chưa được nhập. Vui lòng nhập mã khách hàng", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKH.Focus();
                return false;
            }

            if (isCreate && !Regex.IsMatch(maKH, @"^[A-Za-z0-9_-]+$"))
            {
                MessageBox.Show("Mã khách hàng chỉ nên chứa chữ, số, gạch dưới hoặc gạch ngang.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaKH.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(tenKH) || tenKH.Length > 100)
            {
                MessageBox.Show("Tên khách thuê chưa được nhập. Vui lòng nhập tên khách thuê.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenkhachthue.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(sdt) && !Regex.IsMatch(sdt, @"^0\d{8,10}$"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ (cần 9-11 chữ số, bắt đầu bằng 0).", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(cccd) && !Regex.IsMatch(cccd, @"^\d{9}(\d{3})?$"))
            {
                MessageBox.Show("CCCD/CMND không hợp lệ (cần 9 hoặc 12 chữ số).", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return false;
            }

            return true;
        }

        private bool KhachHangCoDonDatThue(string maKH, SqlTransaction tran = null)
        {
            const string sql = "SELECT COUNT(*) FROM tblDonDatThue WHERE MaKH = @MaKH";
            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
            {
                cmd.Parameters.Add("@MaKH", SqlDbType.NVarChar, 10).Value = maKH;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private bool TrungCCCD(string cccd, string excludeMaKH = null)
        {
            if (string.IsNullOrWhiteSpace(cccd)) return false;

            string sql = "SELECT COUNT(*) FROM tblKhachThue WHERE CCCD = @CCCD";
            if (!string.IsNullOrWhiteSpace(excludeMaKH))
                sql += " AND MaKH <> @ExcludeMaKH";

            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
            {
                cmd.Parameters.Add("@CCCD", SqlDbType.VarChar, 20).Value = cccd;
                if (!string.IsNullOrWhiteSpace(excludeMaKH))
                    cmd.Parameters.Add("@ExcludeMaKH", SqlDbType.NVarChar, 10).Value = excludeMaKH;

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private void btnLam_Click(object sender, EventArgs e)
        {
            ResetInputs();
            dtKhachTam.Rows.Clear();
            LoadKhachThue();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadKhachThue(txtTimkiem.Text);

            if (dgvDanhsachkhachthue.Rows.Count > 0)
            {
                dgvDanhsachkhachthue.ClearSelection();
                dgvDanhsachkhachthue.Rows[0].Selected = true;
                GanDongLenInputs(dgvDanhsachkhachthue.Rows[0]);
            }
            else
            {
                txtMaKH.Clear();
                txtTenkhachthue.Clear();
                txtSDT.Clear();
                txtCCCD.Clear();
                txtDiachi.Clear();
                txtMaKH.ReadOnly = false;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("WRITE", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtMaKH.ReadOnly)
            {
                ResetInputs();
                return;
            }

            string maKH = txtMaKH.Text.Trim();
            string tenKH = txtTenkhachthue.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string diaChi = txtDiachi.Text.Trim();

            if (!KiemTraDuLieuKhachHang(maKH, tenKH, sdt, cccd, isCreate: true))
                return;

            if (!KiemTraDayDuThongTinKhach(maKH, tenKH, sdt, cccd, diaChi))
                return;

            try
            {
                EnsureConnected();

                const string checkSql = "SELECT COUNT(*) FROM tblKhachThue WHERE MaKH = @MaKH";
                using (SqlCommand checkCmd = new SqlCommand(checkSql, Functions.Conn))
                {
                    checkCmd.Parameters.Add("@MaKH", SqlDbType.NVarChar, 10).Value = maKH;
                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Mã khách hàng đã tồn tại.", "Cảnh báo trùng mã",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaKH.Focus();
                        return;
                    }
                }

                if (TrungCCCD(cccd))
                {
                    MessageBox.Show("CCCD này đã được đăng ký cho khách thuê khác.", "Cảnh báo trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCCCD.Focus();
                    return;
                }

                if (dtKhachTam.Columns.Count == 0)
                {
                    dtKhachTam.Columns.Add("MaKH", typeof(string));
                    dtKhachTam.Columns.Add("TenKH", typeof(string));
                    dtKhachTam.Columns.Add("SoDienThoai", typeof(string));
                    dtKhachTam.Columns.Add("CCCD", typeof(string));
                    dtKhachTam.Columns.Add("DiaChi", typeof(string));
                }

                // Chỉ hiện đúng dòng vừa thêm (nếu muốn giữ nhiều dòng chờ lưu thì bỏ dòng Clear() này)
                dtKhachTam.Rows.Clear();
                dtKhachTam.Rows.Add(
                    maKH,
                    tenKH,
                    string.IsNullOrWhiteSpace(sdt) ? string.Empty : sdt,
                    string.IsNullOrWhiteSpace(cccd) ? string.Empty : cccd,
                    string.IsNullOrWhiteSpace(diaChi) ? string.Empty : diaChi);

                _isBindingGrid = true;
                dgvDanhsachkhachthue.DataSource = dtKhachTam;
                _isBindingGrid = false;

                MessageBox.Show("Đã thêm vào bảng chờ lưu. Nhấn [Lưu] để lưu vào CSDL.",
                    "Chờ lưu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi kiểm tra khách thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            private bool KiemTraDayDuThongTinKhach(string maKH, string tenKH, string sdt, string cccd, string diaChi)
        {
            if (string.IsNullOrWhiteSpace(maKH) ||
                string.IsNullOrWhiteSpace(tenKH) ||
                string.IsNullOrWhiteSpace(sdt) ||
                string.IsNullOrWhiteSpace(cccd) ||
                string.IsNullOrWhiteSpace(diaChi))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ Mã KH, Tên khách thuê, Số điện thoại, CCCD và Địa chỉ.",
                    "Thiếu thông tin",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            string sdtDigits = sdt.Trim();
            if (sdtDigits.Length < 9 || sdtDigits.Length > 15 || !long.TryParse(sdtDigits, out _))
            {
                MessageBox.Show("Số điện thoại không hợp lệ.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }

            string cccdDigits = cccd.Trim();
            if (cccdDigits.Length != 9 && cccdDigits.Length != 12 || !long.TryParse(cccdDigits, out _))
            {
                MessageBox.Show("CCCD phải gồm 9 hoặc 12 chữ số.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return false;
            }

            return true;
        }
        

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("WRITE", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtKhachTam.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dòng khách thuê nào chờ lưu. Vui lòng bấm [Thêm] trước.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                EnsureConnected();
                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    const string sql = @"INSERT INTO tblKhachThue (MaKH, TenKH, SoDienThoai, CCCD, DiaChi)
                               VALUES (@MaKH, @TenKH, @SoDienThoai, @CCCD, @DiaChi)";

                    foreach (DataRow r in dtKhachTam.Rows)
                    {
                        string maKH = r["MaKH"].ToString().Trim();
                        string tenKH = r["TenKH"].ToString().Trim();
                        string sdt = r["SoDienThoai"].ToString().Trim();
                        string cccd = r["CCCD"].ToString().Trim();
                        string diaChi = r["DiaChi"].ToString().Trim();

                        using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
                        {
                            cmd.Parameters.Add("@MaKH", SqlDbType.NVarChar, 10).Value = maKH;
                            cmd.Parameters.Add("@TenKH", SqlDbType.NVarChar, 100).Value = tenKH;
                            cmd.Parameters.Add("@SoDienThoai", SqlDbType.VarChar, 15).Value =
                                string.IsNullOrWhiteSpace(sdt) ? (object)DBNull.Value : sdt;
                            cmd.Parameters.Add("@CCCD", SqlDbType.VarChar, 20).Value =
                                string.IsNullOrWhiteSpace(cccd) ? (object)DBNull.Value : cccd;
                            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value =
                                string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                }

                dtKhachTam.Rows.Clear();
                MessageBox.Show("Lưu khách thuê thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetInputs();
                LoadKhachThue();
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi lưu khách thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("WRITE", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMaKH.Text) && dgvDanhsachkhachthue.CurrentRow != null)
            {
                GanDongLenInputs(dgvDanhsachkhachthue.CurrentRow);
            }

            string maKH = txtMaKH.Text.Trim();
            string tenKH = txtTenkhachthue.Text.Trim();
            string sdt = txtSDT.Text.Trim();
            string cccd = txtCCCD.Text.Trim();
            string diaChi = txtDiachi.Text.Trim();

            if (!KiemTraDuLieuKhachHang(maKH, tenKH, sdt, cccd, isCreate: false))
                return;

            try
            {
                EnsureConnected();

                if (TrungCCCD(cccd, excludeMaKH: maKH))
                {
                    MessageBox.Show("CCCD này đã được đăng ký cho khách thuê khác.", "Cảnh báo trùng dữ liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCCCD.Focus();
                    return;
                }

                const string sql = @"UPDATE tblKhachThue
                                   SET TenKH = @TenKH, SoDienThoai = @SoDienThoai, CCCD = @CCCD, DiaChi = @DiaChi
                                   WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.Add("@MaKH", SqlDbType.NVarChar, 10).Value = maKH;
                    cmd.Parameters.Add("@TenKH", SqlDbType.NVarChar, 100).Value = tenKH;
                    cmd.Parameters.Add("@SoDienThoai", SqlDbType.VarChar, 15).Value =
                        string.IsNullOrWhiteSpace(sdt) ? (object)DBNull.Value : sdt;
                    cmd.Parameters.Add("@CCCD", SqlDbType.VarChar, 20).Value =
                        string.IsNullOrWhiteSpace(cccd) ? (object)DBNull.Value : cccd;
                    cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value =
                        string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi;

                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        MessageBox.Show("Không tìm thấy khách thuê để cập nhật.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                MessageBox.Show("Cập nhật khách thuê thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                string tuKhoaHienTai = txtTimkiem.Text;
                ResetInputs();
                txtTimkiem.Text = tuKhoaHienTai;
                LoadKhachThue(tuKhoaHienTai);
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi cập nhật khách thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!CoQuyenNghiepVu("DELETE", out string lyDo))
            {
                MessageBox.Show(lyDo, "Từ chối quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKH = txtMaKH.Text.Trim();

            if (string.IsNullOrWhiteSpace(maKH) && dgvDanhsachkhachthue.CurrentRow != null && !dgvDanhsachkhachthue.CurrentRow.IsNewRow)
            {
                maKH = LayGiaTriAnToan(dgvDanhsachkhachthue.CurrentRow, "MaKH", 0);
            }

            if (string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách thuê cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa khách thuê [{maKH}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                EnsureConnected();

                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    try
                    {
                        if (KhachHangCoDonDatThue(maKH, tran))
                        {
                            tran.Rollback();
                            MessageBox.Show($"Khách thuê [{maKH}] đã có đơn đặt thuê, không thể xóa để bảo toàn lịch sử.",
                                "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        const string sql = "DELETE FROM tblKhachThue WHERE MaKH = @MaKH";
                        using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn, tran))
                        {
                            cmd.Parameters.Add("@MaKH", SqlDbType.NVarChar, 10).Value = maKH;
                            int rows = cmd.ExecuteNonQuery();

                            if (rows == 0)
                            {
                                tran.Rollback();
                                MessageBox.Show("Không tìm thấy khách thuê để xóa.", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }

                MessageBox.Show("Xóa khách thuê thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                string tuKhoaHienTai = txtTimkiem.Text;
                ResetInputs();
                txtTimkiem.Text = tuKhoaHienTai;
                LoadKhachThue(tuKhoaHienTai);
            }
            catch (SqlException ex)
            {
                HienThiLoiSql("Lỗi xóa khách thuê", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show($"{tieuDe}: Khách thuê đang có dữ liệu liên quan, không thể xóa.",
                    "Cảnh báo ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"{tieuDe} (SQL #{ex.Number}): {ex.Message}", "Lỗi CSDL",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void lblDiachi_Click(object sender, EventArgs e)
        {

        }
    }
}