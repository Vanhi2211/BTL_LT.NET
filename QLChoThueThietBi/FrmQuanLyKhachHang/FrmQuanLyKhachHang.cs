using QLChoThueThietBi.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLChoThueThietBi.FrmQuanLyKhachHang
{
    public partial class FrmQuanLyKhachHang : Form
    {
        public FrmQuanLyKhachHang()
        {
            InitializeComponent();
        }

        private void FrmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            CauHinhDataGridView();

            dgvDanhsachkhachthue.CellClick -= dgvDanhsachkhachthue_CellClick;
            dgvDanhsachkhachthue.CellClick += dgvDanhsachkhachthue_CellClick;

            dgvDanhsachkhachthue.CellContentClick -= dgvDanhsachkhachthue_CellClick;
            dgvDanhsachkhachthue.CellContentClick += dgvDanhsachkhachthue_CellClick;

            dgvDanhsachkhachthue.SelectionChanged -= dgvDanhsachkhachthue_SelectionChanged;
            dgvDanhsachkhachthue.SelectionChanged += dgvDanhsachkhachthue_SelectionChanged;

            LoadKhachThue();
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
            try
            {
                Functions.Connect();
                string sql = "SELECT * FROM tblKhachThue";

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    sql += " WHERE MaKH LIKE @kw OR TenKH LIKE @kw OR SoDienThoai LIKE @kw OR CCCD LIKE @kw";
                }

                sql += " ORDER BY MaKH";

                using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
                {
                    if (!string.IsNullOrWhiteSpace(keyword))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@kw", "%" + keyword.Trim() + "%");
                    }

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDanhsachkhachthue.DataSource = dt;
                }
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
            if (e.RowIndex < 0) return;
            GanDongLenInputs(dgvDanhsachkhachthue.Rows[e.RowIndex]);
        }

        private void dgvDanhsachkhachthue_SelectionChanged(object sender, EventArgs e)
        {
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

        private void btnLam_Click(object sender, EventArgs e)
        {
            ResetInputs();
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
                ResetInputs();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaKH.ReadOnly)
            {
                ResetInputs();
                return;
            }

            string maKH = txtMaKH.Text.Trim();
            string tenKH = txtTenkhachthue.Text.Trim();

            if (string.IsNullOrWhiteSpace(maKH) || string.IsNullOrWhiteSpace(tenKH))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã KH và Tên khách thuê.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Functions.Connect();

                string checkSql = "SELECT COUNT(*) FROM tblKhachThue WHERE MaKH = @MaKH";
                using (SqlCommand checkCmd = new SqlCommand(checkSql, Functions.Conn))
                {
                    checkCmd.Parameters.AddWithValue("@MaKH", maKH);
                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Mã khách hàng đã tồn tại.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaKH.Focus();
                        return;
                    }
                }

                string sql = @"INSERT INTO tblKhachThue (MaKH, TenKH, SoDienThoai, CCCD, DiaChi)
                               VALUES (@MaKH, @TenKH, @SoDienThoai, @CCCD, @DiaChi)";

                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.Parameters.AddWithValue("@TenKH", tenKH);
                    cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text.Trim());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiachi.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm khách thuê thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetInputs();
                LoadKhachThue();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text) && dgvDanhsachkhachthue.CurrentRow != null)
            {
                GanDongLenInputs(dgvDanhsachkhachthue.CurrentRow);
            }

            string maKH = txtMaKH.Text.Trim();
            if (string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách thuê cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenkhachthue.Text))
            {
                MessageBox.Show("Vui lòng nhập tên khách thuê.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenkhachthue.Focus();
                return;
            }

            try
            {
                Functions.Connect();
                string sql = @"UPDATE tblKhachThue
                               SET TenKH = @TenKH, SoDienThoai = @SoDienThoai, CCCD = @CCCD, DiaChi = @DiaChi
                               WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.Parameters.AddWithValue("@TenKH", txtTenkhachthue.Text.Trim());
                    cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text.Trim());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiachi.Text.Trim());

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

                ResetInputs();
                LoadKhachThue(txtTimkiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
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
                Functions.Connect();
                string sql = "DELETE FROM tblKhachThue WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    int rows = cmd.ExecuteNonQuery();

                    if (rows == 0)
                    {
                        MessageBox.Show("Không tìm thấy khách thuê để xóa.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                MessageBox.Show("Xóa khách thuê thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ResetInputs();
                LoadKhachThue(txtTimkiem.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }
    }
}