using QLChoThueThietBi.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLChoThueThietBi.FrmLapDonDatThue
{
    public partial class FrmLapDonDatThue : Form
    {// Bảng tạm lưu danh sách thiết bị thêm vào đơn trước khi bấm "Lưu đơn đặt thuê"
        private DataTable dtChiTiet = new DataTable();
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

                LoadComboKhachThue();
                LoadComboNhanVien();
                LoadComboThietBi();
                KhoiTaoBangChiTiet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu form: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboKhachThue()
        {
            // Đổi tên bảng & cột cho đúng CSDL của nhóm (VD: tblKhachThue: MaKH, TenKH)
            string sql = "SELECT MaKH, TenKH FROM tblKhachThue";
            using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboKhachthue.DataSource = dt;
                cboKhachthue.DisplayMember = "TenKH";
                cboKhachthue.ValueMember = "MaKH";
                cboKhachthue.SelectedIndex = -1;
            }
        }

        private void LoadComboNhanVien()
        {
            // Kiểm tra lại tên cột thật trong tblTaiKhoan (VD: MaNV, TenNV hoặc TenDangNhap, HoTen)
            string sql = "SELECT MaNV, TenNV FROM tblTaiKhoan";
            using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboNhanvien.DataSource = dt;
                cboNhanvien.DisplayMember = "TenNV";
                cboNhanvien.ValueMember = "MaNV";
                cboNhanvien.SelectedIndex = -1;
            }
        }

        private void LoadComboThietBi()
        {
            string sql = "SELECT MaTB, TenTB, GiaThietBi FROM tblThietBi";
            using (SqlDataAdapter da = new SqlDataAdapter(sql, Functions.Conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboThietbi.DataSource = dt;
                cboThietbi.DisplayMember = "TenTB";
                cboThietbi.ValueMember = "MaTB";
                cboThietbi.SelectedIndex = -1;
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

            // Đổi dgvChiTiet thành tên DataGridView thật trên form của bạn
            dgvChitietthietbithue.DataSource = dtChiTiet;
            TinhTongTien();
        }

        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in dtChiTiet.Rows)
            {
                tong += Convert.ToDecimal(r["ThanhTien"]);
            }
            txtTongtiendatthue.Text = tong.ToString("N0");
        }
        // Khi chọn thiết bị ở ComboBox -> tự điền Đơn giá
        private void cboThietBi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboThietbi.SelectedIndex < 0 || !(cboThietbi.SelectedItem is DataRowView drv))
            {
                txtDongia.Clear();
                return;
            }
            txtDongia.Text = drv["GiaThietBi"]?.ToString() ?? "0";
        }

        // Nút "Kiểm tra lịch trống"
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
                // Đổi tên bảng đơn đặt thuê / chi tiết đơn cho khớp SQL của nhóm
                string sql = @"
                    SELECT COUNT(*)
                    FROM tblChiTietDonDat ct
                    JOIN tblDonDatThue d ON ct.MaDon = d.MaDon
                    WHERE ct.MaTB = @MaTB
                      AND d.NgayThue < @NgayTra
                      AND d.NgayTra > @NgayThue";

                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@MaTB", cboThietbi.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@NgayThue", ngayThue);
                    cmd.Parameters.AddWithValue("@NgayTra", ngayTra);

                    int soDonTrung = Convert.ToInt32(cmd.ExecuteScalar());
                    if (soDonTrung > 0)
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kiểm tra lịch: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút "Thêm vào đơn"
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

            decimal donGia = decimal.TryParse(txtDongia.Text, out decimal dg) ? dg : 0;
            int soNgay = Math.Max(1, (int)Math.Ceiling((ngayTra - ngayThue).TotalDays));
            decimal thanhTien = donGia * soNgay;
            string maTB = cboThietbi.SelectedValue.ToString();
            string tenTB = drv["TenTB"]?.ToString() ?? "";

            dtChiTiet.Rows.Add(maTB, tenTB, donGia, soNgay, thanhTien);
            TinhTongTien();
        }

        // Nút "Xóa" (xóa dòng đang chọn trên DataGridView chi tiết)
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChitietthietbithue.CurrentRow == null || dgvChitietthietbithue.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn dòng thiết bị cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dtChiTiet.Rows.RemoveAt(dgvChitietthietbithue.CurrentRow.Index);
            TinhTongTien();
        }
        // Nút "Lưu đơn đặt thuê"
        private void btnLuuDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMadondat.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã đơn đặt.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            decimal tienCoc = decimal.TryParse(txtTiencoc.Text, out decimal coc) ? coc : 0;
            decimal tongTien = decimal.TryParse(txtTongtiendatthue.Text, NumberStyles.Any,
                CultureInfo.CurrentCulture, out decimal tt) ? tt : 0;

            try
            {
                Functions.Connect();
                using (SqlTransaction tran = Functions.Conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Lưu bảng đơn đặt thuê (đổi tên bảng/cột cho khớp SQL)
                        string sqlDon = @"INSERT INTO tblDonDatThue
                            (MaDon, MaKH, MaNV, NgayThue, NgayTra, TienCoc, TongTien)
                            VALUES (@MaDon, @MaKH, @MaNV, @NgayThue, @NgayTra, @TienCoc, @TongTien)";

                        using (SqlCommand cmdDon = new SqlCommand(sqlDon, Functions.Conn, tran))
                        {
                            cmdDon.Parameters.AddWithValue("@MaDon", txtMadondat.Text.Trim());
                            cmdDon.Parameters.AddWithValue("@MaKH", cboKhachthue.SelectedValue.ToString());
                            cmdDon.Parameters.AddWithValue("@MaNV", cboNhanvien.SelectedValue.ToString());
                            cmdDon.Parameters.AddWithValue("@NgayThue", ngayThue);
                            cmdDon.Parameters.AddWithValue("@NgayTra", ngayTra);
                            cmdDon.Parameters.AddWithValue("@TienCoc", tienCoc);
                            cmdDon.Parameters.AddWithValue("@TongTien", tongTien);
                            cmdDon.ExecuteNonQuery();
                        }

                        // 2. Lưu từng dòng chi tiết thiết bị thuê
                        string sqlCT = @"INSERT INTO tblChiTietDonDat
                            (MaDon, MaTB, DonGia, SoNgay, ThanhTien)
                            VALUES (@MaDon, @MaTB, @DonGia, @SoNgay, @ThanhTien)";

                        foreach (DataRow r in dtChiTiet.Rows)
                        {
                            using (SqlCommand cmdCT = new SqlCommand(sqlCT, Functions.Conn, tran))
                            {
                                cmdCT.Parameters.AddWithValue("@MaDon", txtMadondat.Text.Trim());
                                cmdCT.Parameters.AddWithValue("@MaTB", r["MaTB"].ToString());
                                cmdCT.Parameters.AddWithValue("@DonGia", Convert.ToDecimal(r["DonGia"]));
                                cmdCT.Parameters.AddWithValue("@SoNgay", Convert.ToInt32(r["SoNgay"]));
                                cmdCT.Parameters.AddWithValue("@ThanhTien", Convert.ToDecimal(r["ThanhTien"]));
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

        // Nút "Hủy đơn đặt"
        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMadondat.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã đơn đặt cần hủy.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Hủy đơn đặt [{txtMadondat.Text.Trim()}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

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
                            cmdCT.Parameters.AddWithValue("@MaDon", txtMadondat.Text.Trim());
                            cmdCT.ExecuteNonQuery();
                        }

                        using (SqlCommand cmdDon = new SqlCommand(
                            "DELETE FROM tblDonDatThue WHERE MaDon = @MaDon", Functions.Conn, tran))
                        {
                            cmdDon.Parameters.AddWithValue("@MaDon", txtMadondat.Text.Trim());
                            cmdDon.ExecuteNonQuery();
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

        // Nút "Làm mới"
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        // Nút "Đóng"
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LamMoiForm()
        {
            txtMadondat.Clear();
            txtTiencoc.Clear();
            txtTongtiendatthue.Clear();
            txtDongia.Clear();
            mskNgaythue.Clear();
            mskNgaytra.Clear();
            cboKhachthue.SelectedIndex = -1;
            cboNhanvien.SelectedIndex = -1;
            cboThietbi.SelectedIndex = -1;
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
    

