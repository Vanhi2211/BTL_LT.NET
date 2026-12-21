using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QLChoThueThietBi.Class;

namespace QLChoThueThietBi
{
    public partial class FrmQuanLyThietBi : Form
    {
        private DataTable tblTB;
        private bool isLoading = false;
        private bool isAdding = false;
        private string duongDanAnh = "";

        public FrmQuanLyThietBi()
        {
            InitializeComponent();
        }
        // Thiết lập form ở chế độ chỉ xem
        private void DatCheDoXem()
        {
            txtMathietbi.ReadOnly = true;
            txtTenthietbi.ReadOnly = true;
            txtGiathietbi.ReadOnly = true;
            txtPhitratre.ReadOnly = true;
            txtPhihuhong.ReadOnly = true;
            txtMota.ReadOnly = true;

            cboNhomthietbi.Enabled = false;
            cboTinhtrang.Enabled = false;

            btnLuu.Enabled = false;
            btnChonanh.Enabled = false;
        }

        // Phân quyền các nút trên form
        private void PhanQuyenForm()
        {
            bool laAdmin = Phanquyen.Admin();

            // Chỉ Admin được thêm thiết bị
            btnThem.Enabled = laAdmin;

            // Chỉ Admin hoặc nhân viên kho được cập nhật tình trạng
            btnSua.Enabled = false;

            // Chỉ Admin được xóa thiết bị
            btnXoa.Enabled = false;

            // Chỉ Admin được chọn ảnh
            btnChonanh.Enabled = false;

            btnLuu.Enabled = false;

            // Tất cả nhân viên chỉ xem thông tin ban đầu
            DatCheDoXem();
        }

        private void FrmQuanLyThietBi_Load(object sender, EventArgs e)
        {
            isLoading = true;

            txtMathietbi.Enabled = false;
            btnLuu.Enabled = false;
            

            KhoiTaoComboTrangThai();

            string sqlNhom = "SELECT MaNhom, TenNhom FROM tblNhomThietBi";
            Functions.FillCombo(sqlNhom, cboNhomthietbi, "MaNhom", "TenNhom");
            cboNhomthietbi.SelectedIndex = -1;

            DataTable dtLoc = Functions.GetDataToTable(sqlNhom);
            DataRow drAll = dtLoc.NewRow();
            drAll["MaNhom"] = "";
            drAll["TenNhom"] = "Tất cả nhóm thiết bị";
            dtLoc.Rows.InsertAt(drAll, 0);

            cboLocnhom.DataSource = dtLoc;
            cboLocnhom.DisplayMember = "TenNhom";
            cboLocnhom.ValueMember = "MaNhom";
            cboLocnhom.SelectedIndex = 0;

            picAnhthietbi.SizeMode = PictureBoxSizeMode.Zoom;

            Load_DataGridView();
            ResetValues();

            isLoading = false;
            PhanQuyenForm();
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

        private void Load_DataGridView()
        {
            string sql;
            sql = "SELECT a.MaTB, a.TenTB, a.MaNhom, b.TenNhom, a.GiaThietBi, a.PhiTraTre, a.PhiHuHong, a.TinhTrang, a.Mota, a.HinhAnh " +
                  "FROM tblThietBi AS a LEFT JOIN tblNhomThietBi AS b ON a.MaNhom = b.MaNhom";

            tblTB = Functions.GetDataToTable(sql);
            dgridThietbi.DataSource = tblTB;

            dgridThietbi.Columns[0].HeaderText = "Mã thiết bị";
            dgridThietbi.Columns[1].HeaderText = "Tên thiết bị";
            dgridThietbi.Columns[2].HeaderText = "Mã nhóm";
            dgridThietbi.Columns[3].HeaderText = "Nhóm thiết bị";
            dgridThietbi.Columns[4].HeaderText = "Giá thiết bị";
            dgridThietbi.Columns[5].HeaderText = "Phí trả trễ";
            dgridThietbi.Columns[6].HeaderText = "Phí hư hỏng";
            dgridThietbi.Columns[7].HeaderText = "Tình trạng";
            dgridThietbi.Columns[8].HeaderText = "Mô tả";
            dgridThietbi.Columns[9].HeaderText = "Hình ảnh";

            dgridThietbi.AllowUserToAddRows = false;
            dgridThietbi.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void ResetValues()
        {
            txtMathietbi.Text = "";
            txtTenthietbi.Text = "";
            cboNhomthietbi.SelectedIndex = -1;
            txtGiathietbi.Text = "0";
            txtPhitratre.Text = "0";
            txtMota.Text = "";
            txtPhihuhong.Text = "0";
            cboTinhtrang.SelectedIndex = 0;
            duongDanAnh = "";

            if (picAnhthietbi.Image != null)
            {
                picAnhthietbi.Image.Dispose();
                picAnhthietbi.Image = null;
            }
        }

        private void HienThiAnhThietBi(string pathAnh)
        {
            if (picAnhthietbi.Image != null)
            {
                picAnhthietbi.Image.Dispose();
                picAnhthietbi.Image = null;
            }

            if (string.IsNullOrWhiteSpace(pathAnh)) return;

            string normalized = pathAnh.Trim()
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            string fileName = Path.GetFileName(normalized);
            string projectDir = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\.."));
            string solutionDir = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\.."));

            string[] candidates =
            {
        Path.IsPathRooted(normalized) ? normalized : Path.Combine(Application.StartupPath, normalized),
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, normalized),
        Path.Combine(Application.StartupPath, "Images", fileName),
        Path.Combine(projectDir, "Images", fileName),
        Path.Combine(solutionDir, "Images", fileName)
    };

            string fullPath = null;
            foreach (string p in candidates)
            {
                if (File.Exists(p))
                {
                    fullPath = p;
                    break;
                }
            }

            if (fullPath == null)
            {
                MessageBox.Show("Không tìm thấy file ảnh: " + normalized, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
            using (var imgTemp = Image.FromStream(fs))
            {
                picAnhthietbi.Image = new Bitmap(imgTemp);
            }
            picAnhthietbi.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void dgridThietbi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string ma;
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMathietbi.Focus();
                return;
            }
            if (tblTB.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (e.RowIndex < 0) return;

            txtMathietbi.Text = dgridThietbi.CurrentRow.Cells["MaTB"].Value.ToString();
            txtTenthietbi.Text = dgridThietbi.CurrentRow.Cells["TenTB"].Value.ToString();
            ma = dgridThietbi.CurrentRow.Cells["MaNhom"].Value.ToString();
            cboNhomthietbi.Text = Functions.GetFieldValues("SELECT TenNhom FROM tblNhomThietBi WHERE MaNhom = N'" + ma + "'");
            txtGiathietbi.Text = dgridThietbi.CurrentRow.Cells["GiaThietBi"].Value.ToString();
            txtPhitratre.Text = dgridThietbi.CurrentRow.Cells["PhiTraTre"].Value.ToString();
            cboTinhtrang.Text = dgridThietbi.CurrentRow.Cells["TinhTrang"].Value.ToString();

            duongDanAnh = dgridThietbi.CurrentRow.Cells["HinhAnh"].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(duongDanAnh))
                duongDanAnh = Functions.GetFieldValues("SELECT HinhAnh FROM tblThietBi WHERE MaTB = N'" + txtMathietbi.Text + "'");
            HienThiAnhThietBi(duongDanAnh);

            txtMota.Text = Functions.GetFieldValues("SELECT Mota FROM tblThietBi WHERE MaTB = N'" + txtMathietbi.Text + "'");
            txtPhihuhong.Text = dgridThietbi.CurrentRow.Cells["PhiHuHong"].Value?.ToString() ?? "0";

            btnSua.Enabled = true;
            btnXoa.Enabled = true;
           
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            
            btnLuu.Enabled = true;
            btnThem.Enabled = false;
            ResetValues();
            txtMathietbi.Enabled = true;
            txtMathietbi.Focus();
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            if (tblTB.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMathietbi.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            isAdding = false;
            txtMathietbi.Enabled = false;
            txtTenthietbi.Enabled = true;
            cboNhomthietbi.Enabled = true;
            txtGiathietbi.Enabled = true;
            txtPhitratre.Enabled = true;
            txtPhihuhong.Enabled = true;
            cboTinhtrang.Enabled = true;
            txtMota.Enabled = true;
            btnChonanh.Enabled = true;
            btnLuu.Enabled = true;
            btnThem.Enabled = true;
            btnXoa.Enabled = true;
            txtTenthietbi.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;
            if (txtMathietbi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập mã thiết bị", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMathietbi.Focus();
                return;
            }
            if (txtTenthietbi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập tên thiết bị", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenthietbi.Focus();
                return;
            }
            if (cboNhomthietbi.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải nhập nhóm thiết bị", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhomthietbi.Focus();
                return;
            }
            if (!decimal.TryParse(txtGiathietbi.Text.Trim(), out decimal giaTB))
            {
                MessageBox.Show("Giá thiết bị phải là số hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtGiathietbi.Focus();
                return;
            }
            if (!decimal.TryParse(txtPhitratre.Text.Trim(), out decimal phiTre))
            {
                MessageBox.Show("Phí trả trễ phải là số hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhitratre.Focus();
                return;
            }
            if (!decimal.TryParse(txtPhihuhong.Text.Trim(), out decimal phiHuHong) || phiHuHong < 0)
            {
                MessageBox.Show("Phí hư hỏng phải là số hợp lệ (>= 0)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhihuhong.Focus();
                return;
            }
            string maNhom = cboNhomthietbi.SelectedValue?.ToString() ?? "";
            string tinhTrang = cboTinhtrang.Text.Trim();
            string moTa = txtMota.Text.Trim().Replace("'", "''");
            string anhSql = duongDanAnh.Replace("'", "''");

            if (isAdding)
            {
                sql = "SELECT MaTB FROM tblThietBi WHERE MaTB = N'" + txtMathietbi.Text.Trim() + "'";
                if (Functions.CheckKey(sql))
                {
                    MessageBox.Show("Mã thiết bị này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMathietbi.Focus();
                    txtMathietbi.Text = "";
                    return;
                }

                sql = "INSERT INTO tblThietBi(MaTB, TenTB, MaNhom, GiaThietBi, PhiTraTre, PhiHuHong, TinhTrang, Mota, HinhAnh) VALUES(" +
                   "N'" + txtMathietbi.Text.Trim() + "'," +
                   "N'" + txtTenthietbi.Text.Trim() + "'," +
                   "N'" + maNhom + "'," +
                   giaTB.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," +
                   phiTre.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," +
                   phiHuHong.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," +
                   "N'" + tinhTrang + "'," +
                   "N'" + moTa + "'," +
                   "N'" + anhSql + "')";

                Functions.RunSql(sql);
                Load_DataGridView();
                ResetValues();
                btnXoa.Enabled = true;
                btnThem.Enabled = true;
                btnSua.Enabled = true;
               
                btnLuu.Enabled = false;
                txtMathietbi.Enabled = false;
                isAdding = false;
            }
            else
            {
                sql = "UPDATE tblThietBi SET " +
                  "TenTB = N'" + txtTenthietbi.Text.Trim() + "'," +
                  "MaNhom = N'" + maNhom + "'," +
                  "GiaThietBi = " + giaTB.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," +
                  "PhiTraTre = " + phiTre.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," +
                  "PhiHuHong = " + phiHuHong.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," +
                  "TinhTrang = N'" + tinhTrang + "'," +
                  "Mota = N'" + moTa + "'," +
                  "HinhAnh = N'" + anhSql + "' " +
                  "WHERE MaTB = N'" + txtMathietbi.Text.Trim() + "'";

                Functions.RunSql(sql);
                Load_DataGridView();
                ResetValues();
               
                btnLuu.Enabled = false;
                txtMathietbi.Enabled = false;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string sql;
            if (tblTB.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtMathietbi.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Bạn có muốn xoá không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                sql = "DELETE tblThietBi WHERE MaTB = N'" + txtMathietbi.Text + "'";
                Functions.RunSqlDel(sql);
                Load_DataGridView();
                ResetValues();
            }
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            ResetValues();
            txtTimkiem.Text = "";
            if (cboLocnhom.Items.Count > 0) cboLocnhom.SelectedIndex = 0;
            if (cboLoctrangthai.Items.Count > 0) cboLoctrangthai.SelectedIndex = 0;
            Load_DataGridView();
        }

        private void btnChonanh_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlgOpen = new OpenFileDialog();
            dlgOpen.Title = "Chọn ảnh thiết bị";
            dlgOpen.Filter = "Bitmap(*.bmp)|*.bmp|JPEG(*.jpg)|*.jpg|PNG(*.png)|*.png|All files(*.*)|*.*";
            if (dlgOpen.ShowDialog() == DialogResult.OK)
            {
                string sourcePath = dlgOpen.FileName;
                string imagesDir = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(imagesDir))
                    Directory.CreateDirectory(imagesDir);

                string fileName = Path.GetFileName(sourcePath);
                string destPath = Path.Combine(imagesDir, fileName);
                if (!string.Equals(sourcePath, destPath, StringComparison.OrdinalIgnoreCase))
                    File.Copy(sourcePath, destPath, true);

                duongDanAnh = Path.Combine("Images", fileName);
                HienThiAnhThietBi(duongDanAnh);
            }
        }

        private void LocDanhSachThietBi()
        {
            if (isLoading) return;

            string sql = "SELECT a.MaTB, a.TenTB, a.MaNhom, b.TenNhom, a.GiaThietBi, a.PhiTraTre, a.PhiHuHong, a.TinhTrang, a.Mota, a.HinhAnh " +
                         "FROM tblThietBi AS a LEFT JOIN tblNhomThietBi AS b ON a.MaNhom = b.MaNhom WHERE 1=1";

            string tuKhoa = txtTimkiem.Text.Trim().Replace("'", "''");
            if (tuKhoa != "")
                sql += " AND (a.TenTB LIKE N'%" + tuKhoa + "%' OR a.MaTB LIKE N'%" + tuKhoa + "%')";

            string maNhom = cboLocnhom.SelectedValue?.ToString() ?? "";
            if (maNhom != "")
                sql += " AND a.MaNhom = N'" + maNhom.Replace("'", "''") + "'";

            if (cboLoctrangthai.SelectedIndex > 0)
            {
                string tt = cboLoctrangthai.SelectedItem.ToString().Replace("'", "''");
                sql += " AND a.TinhTrang = N'" + tt + "'";
            }

            tblTB = Functions.GetDataToTable(sql);
            dgridThietbi.DataSource = tblTB;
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
    }
}