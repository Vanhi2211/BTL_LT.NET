using QLChoThueThietBi.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            try
            {
                Functions.Connect();

                string sql = "SELECT * FROM tblKhachThue";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDanhsachkhachthue.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đổ dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // cboLoctrangthai.SelectedIndex = 0; // Mặc định chọn "Tất cả"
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
        private void dgvDanhsachkhachthue_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDanhsachkhachthue.Rows[e.RowIndex];
            txtMaKH.Text = row.Cells["MaKH"].Value?.ToString() ?? "";
            txtTenkhachthue.Text = row.Cells["Tenkhachthue"].Value?.ToString() ?? "";
            txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
            txtCCCD.Text = row.Cells["CCCD"].Value?.ToString() ?? "";
            txtDiachi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";
            txtMaKH.ReadOnly = true; // Đang chọn bản ghi có sẵn thì khóa sửa Mã KH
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

        // Nút Làm mới
        private void btnLam_Click(object sender, EventArgs e)
        {
            ResetInputs();
            LoadKhachThue();
        }

        // Nút Đóng
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // Nút Tim kiem
        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadKhachThue(txtTimkiem.Text);
        }
        // Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text) || string.IsNullOrWhiteSpace(txtTenkhachthue.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã KH và Tên khách thuê.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Functions.Connect();
                string sql = @"INSERT INTO tblKhachThue (MaKH, TenKH, SoDienThoai, CCCD, DiaChi)
                     VALUES (@MaKH, @TenKH, @SoDienThoai, @CCCD, @DiaChi)";

                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenKH", txtTenkhachthue.Text.Trim());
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

        // Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách thuê cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenKH", txtTenkhachthue.Text.Trim());
                    cmd.Parameters.AddWithValue("@SoDienThoai", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@CCCD", txtCCCD.Text.Trim());
                    cmd.Parameters.AddWithValue("@DiaChi", txtDiachi.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cập nhật khách thuê thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetInputs();
                LoadKhachThue();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách thuê cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa khách thuê [{txtMaKH.Text.Trim()}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Functions.Connect();
                string sql = "DELETE FROM tblKhachThue WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", txtMaKH.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa khách thuê thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetInputs();
                LoadKhachThue();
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
