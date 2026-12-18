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

namespace QLChoThueThietBi.FrmBanGiaoThietBi
{
    public partial class FrmBanGiaoThietBi : Form
    {
        //Đổ danh sách Mã đơn vào ComboBox và tự điền thông tin đơn đặt thuê
        private string _connectionString = Class.Functions.connString;
        //@"Data Source=LAPTOP-DKK2Q8ET\SQLEXPRESS;Initial Catalog=Quanlychothuethietbi;Integrated Security=True";

        public FrmBanGiaoThietBi()
        {
            InitializeComponent();
        }

        private void FrmBanGiaoThietBi_Load(object sender, EventArgs e)
        {
            dtpNgaybangiao.Value = DateTime.Now;
            LoadDanhSachMaDon();
        }

        private void LoadDanhSachMaDon()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string sql = "SELECT MaDonDat FROM dbo.tblDonDatThue ORDER BY MaDonDat DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        cboMadon.DataSource = dt;
                        cboMadon.DisplayMember = "MaDonDat";
                        cboMadon.ValueMember = "MaDonDat";
                        cboMadon.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách mã đơn:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboMadon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMadon.SelectedValue == null || cboMadon.SelectedValue is DataRowView)
                return;

            string maDon = cboMadon.SelectedValue.ToString();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string sql = @"
                SELECT TOP 1 kh.TenKH, dd.NgayThue, dd.NgayTra
                FROM dbo.tblDonDatThue dd
                LEFT JOIN dbo.tblKhachThue kh ON dd.MaKH = kh.MaKH
                WHERE dd.MaDonDat = @MaDonDat";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDonDat", maDon);
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtKhachhang.Text = reader["TenKH"]?.ToString() ?? "";
                                txtNgaybatdau.Text = reader["NgayThue"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["NgayThue"]).ToString("dd/MM/yyyy")
                                    : "";
                                txtNgayketthuc.Text = reader["NgayTra"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["NgayTra"]).ToString("dd/MM/yyyy")
                                    : "";

                                LoadChiTietTheoMaDon(maDon);
                            }
                            else
                            {
                                XoaThongTinDon();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy thông tin đơn thuê:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //Khi chọn Mã đơn (cboMadon), đổ danh sách thiết bị thuộc đơn đó lên dgridChiTietBanGiao, đồng thời có hàm XoaThongTinDon() để dọn sạch các ô thông tin đơn và bảng chi tiết khi cần.
        private void XoaThongTinDon()
        {
            txtKhachhang.Clear();
            txtNgaybatdau.Clear();
            txtNgayketthuc.Clear();
            txtGhichu.Clear();
            dgridChiTietBanGiao.DataSource = null;
        }

        private void LoadChiTietTheoMaDon(string maDon)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    string sql = @"
                SELECT ct.MaTB, tb.TenTB, ct.GiaThietBi, ct.PhiTraTre, tb.TinhTrang
                FROM dbo.tblChiTietThue ct
                LEFT JOIN dbo.tblThietBi tb ON ct.MaTB = tb.MaTB
                WHERE ct.MaDonDat = @MaDonDat";

                    using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@MaDonDat", maDon);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgridChiTietBanGiao.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết thiết bị theo mã đơn:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // KIỂM TRA

        private void btnKiemTra_Click(object sender, EventArgs e)
        {

        }

        // XÁC NHẬN

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (cboMadon.SelectedValue == null || string.IsNullOrWhiteSpace(cboMadon.Text))
            {
                MessageBox.Show("Vui lòng chọn Mã đơn trước khi xác nhận bàn giao!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMadon.Focus();
                return;
            }

            if (dgridChiTietBanGiao.Rows.Count == 0 || (dgridChiTietBanGiao.Rows.Count == 1 && dgridChiTietBanGiao.Rows[0].IsNewRow))
            {
                MessageBox.Show("Không có thiết bị nào trong danh sách để bàn giao!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDon = cboMadon.SelectedValue.ToString();
            DateTime ngayBanGiao = dtpNgaybangiao.Value;
            string nhanVienBanGiao = txtNhanvienbangiao.Text.Trim();
            string ghiChu = txtGhichu.Text.Trim();

            DialogResult confirm = MessageBox.Show(
                $"Xác nhận bàn giao thiết bị cho đơn '{maDon}'?",
                "Xác nhận bàn giao",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1. Lưu phiếu bàn giao (đổi tên cột trong tblBanGiao cho khớp CSDL của bạn nếu cần)
                    string insertBanGiao = @"
                INSERT INTO dbo.tblBanGiao (MaDon, NgayBanGiao, NhanVienBanGiao, GhiChu)
                VALUES (@MaDon, @NgayBanGiao, @NhanVienBanGiao, @GhiChu)";

                    using (SqlCommand cmdBG = new SqlCommand(insertBanGiao, conn, tran))
                    {
                        cmdBG.Parameters.AddWithValue("@MaDon", maDon);
                        cmdBG.Parameters.AddWithValue("@NgayBanGiao", ngayBanGiao);
                        cmdBG.Parameters.AddWithValue("@NhanVienBanGiao", string.IsNullOrEmpty(nhanVienBanGiao) ? (object)DBNull.Value : nhanVienBanGiao);
                        cmdBG.Parameters.AddWithValue("@GhiChu", string.IsNullOrEmpty(ghiChu) ? (object)DBNull.Value : ghiChu);
                        cmdBG.ExecuteNonQuery();
                    }

                    // 2. Cập nhật tình trạng từng thiết bị thuộc đơn
                    string updateTB = @"
                UPDATE dbo.tblThietBi
                SET TinhTrang = N'Đang cho thuê'
                WHERE MaTB = @MaTB";

                    foreach (DataGridViewRow row in dgridChiTietBanGiao.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string maTB = row.Cells["MaTB"]?.Value?.ToString();
                        if (string.IsNullOrWhiteSpace(maTB)) continue;

                        using (SqlCommand cmdTB = new SqlCommand(updateTB, conn, tran))
                        {
                            cmdTB.Parameters.AddWithValue("@MaTB", maTB);
                            cmdTB.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();
                    MessageBox.Show("Xác nhận bàn giao thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cboMadon.SelectedIndex = -1;
                    XoaThongTinDon();
                    txtNhanvienbangiao.Clear();
                    dtpNgaybangiao.Value = DateTime.Now;
                }
                catch (Exception ex)
                {
                    try { tran.Rollback(); } catch { }
                    MessageBox.Show("Lỗi khi xác nhận bàn giao:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // HỦY, ĐÓNG

        private void btnHuy_Click(object sender, EventArgs e)
        {
            cboMadon.SelectedIndex = -1;
            XoaThongTinDon();
            txtNhanvienbangiao.Clear();
            dtpNgaybangiao.Value = DateTime.Now;
            cboMadon.Focus();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}