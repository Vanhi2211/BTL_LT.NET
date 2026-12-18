using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLChoThueThietBi
{
    public partial class FrmQuanLyThietBi : Form
    {
        private readonly string _connectionString = Class.Functions.connString;
        //@"Data Source=LAPTOP-DKK2Q8ET\SQLEXPRESS;Initial Catalog=Quanlychothuethietbi;Integrated Security=True;TrustServerCertificate=True";
        private bool _isLoading = false;
        public FrmQuanLyThietBi()
        {
            InitializeComponent();
        }

        private void FrmQuanLyThietBi_Load(object sender, EventArgs e)
        {
            try
            {
                _isLoading = true;
                LoadNhomThietBi();
                KhoiTaoComboTrangThai();
                _isLoading = false;

                LoadDanhSachThietBi();
            }
            catch (Exception ex)
            {
                _isLoading = false;
                MessageBox.Show("Lỗi kết nối hoặc tải dữ liệu:\n" + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoiTaoComboTrangThai()
        {
            cboLoctrangthai.Items.Clear();
            cboLoctrangthai.Items.Add("Tất cả trạng thái");
            cboLoctrangthai.Items.Add("Sẵn sàng");
            cboLoctrangthai.Items.Add("Đang thuê");
            cboLoctrangthai.Items.Add("Bảo trì");
            cboLoctrangthai.SelectedIndex = 0;

            if (cboTinhtrang.Items.Count == 0)
            {
                cboTinhtrang.Items.Add("Sẵn sàng");
                cboTinhtrang.Items.Add("Đang thuê");
                cboTinhtrang.Items.Add("Bảo trì");
            }
        }

        private void LocDanhSachThietBi()
        {
            if (_isLoading) return;

            string tuKhoa = txtTimkiem.Text.Trim();
            string maNhom = cboLocnhom.SelectedValue?.ToString() ?? "";
            string trangThai = cboLoctrangthai.SelectedIndex > 0
                ? cboLoctrangthai.SelectedItem?.ToString() ?? ""
                : "";

            string query = @"
        SELECT 
            tb.MaTB,
            tb.TenTB,
            tb.MaNhom,
            n.TenNhom,
            tb.GiaThietBi,
            tb.PhiTraTre,
            tb.PhiHuHong,
            tb.TinhTrang,
            tb.Mota,
            tb.HinhAnh
        FROM dbo.tblThietBi tb
        LEFT JOIN dbo.tblNhomThietBi n ON tb.MaNhom = n.MaNhom
        WHERE 1 = 1";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.Connection = conn;

                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    query += " AND (tb.TenTB LIKE @TuKhoa OR tb.MaTB LIKE @TuKhoa)";
                    cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                }

                if (!string.IsNullOrEmpty(maNhom))
                {
                    query += " AND tb.MaNhom = @MaNhom";
                    cmd.Parameters.AddWithValue("@MaNhom", maNhom);
                }

                if (!string.IsNullOrEmpty(trangThai))
                {
                    query += " AND tb.TinhTrang = @TrangThai";
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                }

                cmd.CommandText = query;

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgridThietbi.DataSource = dt;
                }
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            LocDanhSachThietBi();
        }

        private void cboLocnhom_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocDanhSachThietBi();
        }

        private void cboLoctrangthai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocDanhSachThietBi();
        }

        private string _duongDanAnhHienTai = "";

        private void LamMoiForm()
        {
            txtMathietbi.Clear();
            txtTenthietbi.Clear();
            txtGiathietbi.Clear();
            txtPhitratre.Clear();
            txtMota.Clear();

            if (cboNhomthietbi.Items.Count > 0)
                cboNhomthietbi.SelectedIndex = 0;

            if (cboTinhtrang.Items.Count > 0)
                cboTinhtrang.SelectedIndex = 0;

            _duongDanAnhHienTai = "";

            if (picAnhthietbi.Image != null)
            {
                picAnhthietbi.Image.Dispose();
                picAnhthietbi.Image = null;
            }

            txtMathietbi.Focus();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        //CHỌN ẢNH

        private void btnChonanh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh thiết bị";
                ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|All Files (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string sourcePath = ofd.FileName;

                    // Lưu copy vào thư mục Images cạnh file .exe để dùng đường dẫn tương đối gọn gàng
                    string imagesDir = Path.Combine(Application.StartupPath, "Images");
                    if (!Directory.Exists(imagesDir))
                    {
                        Directory.CreateDirectory(imagesDir);
                    }

                    string fileName = Path.GetFileName(sourcePath);
                    string destPath = Path.Combine(imagesDir, fileName);

                    if (!string.Equals(sourcePath, destPath, StringComparison.OrdinalIgnoreCase))
                    {
                        File.Copy(sourcePath, destPath, true);
                    }

                    // Lưu đường dẫn tương đối kiểu "Images\tenfile.jpg" cho khớp dữ liệu trong DB
                    _duongDanAnhHienTai = Path.Combine("Images", fileName);
                    HienThiAnhThietBi(_duongDanAnhHienTai);
                }
            }
        }

        //THÊM, SỬA, LƯU

        //Để form hoạt động logic và không bị nhầm giữa thêm mới với sửa thiết bị đang chọn, mình dùng 1 biến cờ _isAdding

        private bool _isAdding = false;

        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            LamMoiForm();
            txtMathietbi.ReadOnly = false;
            txtMathietbi.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMathietbi.Text))
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trong danh sách trước khi sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isAdding = false;
            txtMathietbi.ReadOnly = true;
            txtTenthietbi.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string maTB = txtMathietbi.Text.Trim();
            string tenTB = txtTenthietbi.Text.Trim();
            string maNhom = cboNhomthietbi.SelectedValue?.ToString() ?? "";
            string tinhTrang = cboTinhtrang.Text.Trim();
            string moTa = txtMota.Text.Trim();

            if (string.IsNullOrEmpty(maTB) || string.IsNullOrEmpty(tenTB))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã thiết bị và Tên thiết bị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtGiathietbi.Text.Trim(), out decimal giaThietBi))
            {
                MessageBox.Show("Giá thiết bị phải là số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiathietbi.Focus();
                return;
            }

            if (!decimal.TryParse(txtPhitratre.Text.Trim(), out decimal phiTraTre))
            {
                MessageBox.Show("Phí trả trễ phải là số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhitratre.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query;

                    if (_isAdding)
                    {
                        // Kiểm tra trùng mã trước khi thêm
                        using (SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM dbo.tblThietBi WHERE MaTB = @MaTB", conn))
                        {
                            cmdCheck.Parameters.AddWithValue("@MaTB", maTB);
                            int count = (int)cmdCheck.ExecuteScalar();
                            if (count > 0)
                            {
                                MessageBox.Show("Mã thiết bị này đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }

                        query = @"
                    INSERT INTO dbo.tblThietBi (MaTB, TenTB, MaNhom, GiaThietBi, PhiTraTre, PhiHuHong, TinhTrang, Mota, HinhAnh)
                    VALUES (@MaTB, @TenTB, @MaNhom, @GiaThietBi, @PhiTraTre, 0, @TinhTrang, @Mota, @HinhAnh)";
                    }
                    else
                    {
                        query = @"
                    UPDATE dbo.tblThietBi
                    SET TenTB = @TenTB,
                        MaNhom = @MaNhom,
                        GiaThietBi = @GiaThietBi,
                        PhiTraTre = @PhiTraTre,
                        TinhTrang = @TinhTrang,
                        Mota = @Mota,
                        HinhAnh = @HinhAnh
                    WHERE MaTB = @MaTB";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTB", maTB);
                        cmd.Parameters.AddWithValue("@TenTB", tenTB);
                        cmd.Parameters.AddWithValue("@MaNhom", maNhom);
                        cmd.Parameters.AddWithValue("@GiaThietBi", giaThietBi);
                        cmd.Parameters.AddWithValue("@PhiTraTre", phiTraTre);
                        cmd.Parameters.AddWithValue("@TinhTrang", tinhTrang);
                        cmd.Parameters.AddWithValue("@Mota", moTa);
                        cmd.Parameters.AddWithValue("@HinhAnh", string.IsNullOrEmpty(_duongDanAnhHienTai) ? (object)DBNull.Value : _duongDanAnhHienTai);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(_isAdding ? "Thêm thiết bị thành công!" : "Cập nhật thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _isAdding = false;
                txtMathietbi.ReadOnly = false;
                LocDanhSachThietBi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // XÓA

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maTB = txtMathietbi.Text.Trim();
            if (string.IsNullOrEmpty(maTB))
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trong danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị có mã '{maTB}' không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.tblThietBi WHERE MaTB = @MaTB";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTB", maTB);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LamMoiForm();
                            txtMathietbi.ReadOnly = false;
                            LocDanhSachThietBi();
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy thiết bị cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "Không thể xóa thiết bị này vì đang có dữ liệu liên quan trong phiếu thuê/bàn giao!",
                    "Không thể xóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa thiết bị:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadNhomThietBi()
        {
            string query = "SELECT MaNhom, TenNhom FROM dbo.tblNhomThietBi";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dtNhom = new DataTable();
                da.Fill(dtNhom);

                cboNhomthietbi.DataSource = dtNhom.Copy();
                cboNhomthietbi.DisplayMember = "TenNhom";
                cboNhomthietbi.ValueMember = "MaNhom";

                DataTable dtLoc = dtNhom.Copy();
                DataRow drAll = dtLoc.NewRow();
                drAll["MaNhom"] = "";
                drAll["TenNhom"] = "Tất cả nhóm thiết bị";
                dtLoc.Rows.InsertAt(drAll, 0);

                cboLocnhom.DataSource = dtLoc;
                cboLocnhom.DisplayMember = "TenNhom";
                cboLocnhom.ValueMember = "MaNhom";
                cboLocnhom.SelectedIndex = 0;
            }
        }

        private void LoadDanhSachThietBi()
        {
            string query = @"
                SELECT 
                    tb.MaTB,
                    tb.TenTB,
                    tb.MaNhom,
                    n.TenNhom,
                    tb.GiaThietBi,
                    tb.PhiTraTre,
                    tb.PhiHuHong,
                    tb.TinhTrang,
                    tb.Mota,
                    tb.HinhAnh
                FROM dbo.tblThietBi tb
                LEFT JOIN dbo.tblNhomThietBi n ON tb.MaNhom = n.MaNhom";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dtThietBi = new DataTable();
                da.Fill(dtThietBi);
                dgridThietbi.DataSource = dtThietBi;
            }
        }

        private void dgridThietbi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgridThietbi.Rows[e.RowIndex];

            txtMathietbi.Text = row.Cells["MaTB"].Value?.ToString() ?? "";
            txtTenthietbi.Text = row.Cells["TenTB"].Value?.ToString() ?? "";
            txtGiathietbi.Text = row.Cells["GiaThietBi"].Value?.ToString() ?? "";
            txtPhitratre.Text = row.Cells["PhiTraTre"].Value?.ToString() ?? "";
            txtMota.Text = row.Cells["Mota"].Value?.ToString() ?? "";

            if (row.Cells["MaNhom"].Value != null && row.Cells["MaNhom"].Value != DBNull.Value)
            {
                cboNhomthietbi.SelectedValue = row.Cells["MaNhom"].Value.ToString();
            }

            string tinhTrang = row.Cells["TinhTrang"].Value?.ToString() ?? "";
            cboTinhtrang.Text = tinhTrang;

            string duongDanAnh = row.Cells["HinhAnh"].Value?.ToString() ?? "";
            HienThiAnhThietBi(duongDanAnh);
        }

        private void HienThiAnhThietBi(string duongDanAnh)
        {
            if (picAnhthietbi.Image != null)
            {
                picAnhthietbi.Image.Dispose();
                picAnhthietbi.Image = null;
            }

            if (string.IsNullOrWhiteSpace(duongDanAnh)) return;

            string fullPath = Path.IsPathRooted(duongDanAnh)
                ? duongDanAnh
                : Path.Combine(Application.StartupPath, duongDanAnh);

            if (File.Exists(fullPath))
            {
                using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                using (var imgTemp = Image.FromStream(fs))
                {
                    picAnhthietbi.Image = new Bitmap(imgTemp);
                }
                picAnhthietbi.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }
    }
}