using QLChoThueThietBi.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLChoThueThietBi.FrmBanGiaoThietBi
{
    public partial class FrmBanGiaoThietBi : Form
    {
        private DataTable tblChiTiet;
        private bool isLoading = false;

        public FrmBanGiaoThietBi()
        {
            InitializeComponent();
        }

        private void FrmBanGiaoThietBi_Load(object sender, EventArgs e)
        {
            isLoading = true;

            dtpNgaybangiao.Value = DateTime.Now;
            Functions.FillCombo("SELECT MaDonDat FROM tblDonDatThue ORDER BY MaDonDat DESC", cboMadon, "MaDonDat", "MaDonDat");
            cboMadon.SelectedIndex = -1;

            XoaThongTinDon();
            LoadDanhSachBanGiao();
            isLoading = false;

            txtNhanvienbangiao.Enabled = true;
            txtNhanvienbangiao.ReadOnly = false;
            txtNhanvienbangiao.BringToFront();
        }

    
        private void cboMadon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            btnXacNhan.Enabled = true;

            if (cboMadon.SelectedValue == null || cboMadon.SelectedValue is DataRowView)
                return;

            string maDon = cboMadon.SelectedValue.ToString().Trim();
            if (string.IsNullOrEmpty(maDon))
            {
                XoaThongTinDon();
                btnXacNhan.Enabled = true;
                return;

            }

            string maKH = Functions.GetFieldValues("SELECT MaKH FROM tblDonDatThue WHERE MaDonDat = N'" + maDon.Replace("'", "''") + "'");
            txtKhachhang.Text = Functions.GetFieldValues("SELECT TenKH FROM tblKhachThue WHERE MaKH = N'" + maKH.Replace("'", "''") + "'");

            string ngayThue = Functions.GetFieldValues("SELECT NgayThue FROM tblDonDatThue WHERE MaDonDat = N'" + maDon.Replace("'", "''") + "'");
            string ngayTra = Functions.GetFieldValues("SELECT NgayTra FROM tblDonDatThue WHERE MaDonDat = N'" + maDon.Replace("'", "''") + "'");

            txtNgaybatdau.Text = DateTime.TryParse(ngayThue, out DateTime dtBD) ? dtBD.ToString("dd/MM/yyyy") : "";
            txtNgayketthuc.Text = DateTime.TryParse(ngayTra, out DateTime dtKT) ? dtKT.ToString("dd/MM/yyyy") : "";

            LoadChiTietTheoMaDon(maDon);
           
            DataTable dtBG = Functions.GetDataToTable(
            "SELECT TOP 1 MaBanGiao, MaNV, NgayBanGiao, GhiChu " +
            "FROM tblBanGiao WHERE LTRIM(RTRIM(MaDonDat)) = N'" + maDon.Replace("'", "''") + "'");

            if (dtBG != null && dtBG.Rows.Count > 0)
            {
                DataRow r = dtBG.Rows[0];
                txtMabangiao.Text = r["MaBanGiao"]?.ToString().Trim() ?? "";
                txtNhanvienbangiao.Text = r["MaNV"]?.ToString().Trim() ?? "";
                txtGhichu.Text = r["GhiChu"]?.ToString() ?? "";
                if (DateTime.TryParse(r["NgayBanGiao"]?.ToString(), out DateTime dtBGTime))
                    dtpNgaybangiao.Value = dtBGTime;

                txtMabangiao.ReadOnly = true;
                btnXacNhan.Enabled = false;
            }
            else
            {
                txtMabangiao.Text = "";
                txtMabangiao.ReadOnly = false;
                btnXacNhan.Enabled = true;
            }
        }

        private void LoadDanhSachBanGiao()
        {
            string sql = "SELECT MaBanGiao, MaDonDat, MaNV, NgayBanGiao, GhiChu " +
                         "FROM tblBanGiao " +
                         "ORDER BY MaBanGiao DESC";

            DataTable dt = Functions.GetDataToTable(sql);
            dgridChiTietBanGiao.DataSource = dt;

            if (dgridChiTietBanGiao.Columns.Count >= 5)
            {
                dgridChiTietBanGiao.Columns[0].HeaderText = "Mã bàn giao";
                dgridChiTietBanGiao.Columns[1].HeaderText = "Mã đơn đặt";
                dgridChiTietBanGiao.Columns[2].HeaderText = "Mã nhân viên";
                dgridChiTietBanGiao.Columns[3].HeaderText = "Ngày bàn giao";
                dgridChiTietBanGiao.Columns[4].HeaderText = "Ghi chú";
            }

            dgridChiTietBanGiao.AllowUserToAddRows = false;
            dgridChiTietBanGiao.EditMode = DataGridViewEditMode.EditProgrammatically;
        }
        private void XoaThongTinDon()
        {
            txtKhachhang.Text = "";
            txtNgaybatdau.Text = "";
            txtNgayketthuc.Text = "";
            txtGhichu.Text = "";
           // dgridChiTietBanGiao.DataSource = null;
            tblChiTiet = null;
            txtMabangiao.Text = "";
            txtMabangiao.ReadOnly = false;
        }

        private void LoadChiTietTheoMaDon(string maDon)
        {
            string sql = "SELECT ct.MaTB, tb.TenTB, ct.GiaThietBi, ct.PhiTraTre, tb.TinhTrang " +
                         "FROM tblChiTietThue AS ct LEFT JOIN tblThietBi AS tb ON ct.MaTB = tb.MaTB " +
                         "WHERE ct.MaDonDat = N'" + maDon.Replace("'", "''") + "'";

            tblChiTiet = Functions.GetDataToTable(sql);
            dgridChiTietBanGiao.DataSource = tblChiTiet;

            if (dgridChiTietBanGiao.Columns.Count >= 5)
            {
                dgridChiTietBanGiao.Columns[0].HeaderText = "Mã thiết bị";
                dgridChiTietBanGiao.Columns[1].HeaderText = "Tên thiết bị";
                dgridChiTietBanGiao.Columns[2].HeaderText = "Giá thiết bị";
                dgridChiTietBanGiao.Columns[3].HeaderText = "Phí trả trễ";
                dgridChiTietBanGiao.Columns[4].HeaderText = "Tình trạng";
            }

            dgridChiTietBanGiao.AllowUserToAddRows = false;
            dgridChiTietBanGiao.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private string TaoMaBanGiao()
        {
            return "BG" + DateTime.Now.ToString("HHmmss");
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            string maDon = cboMadon.Text.Trim();
            if (cboMadon.SelectedIndex == -1 || string.IsNullOrEmpty(maDon))
            {
                MessageBox.Show("Bạn phải chọn mã đơn đặt thuê!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMadon.Focus();
                return;
            }

            string maDonSql = maDon.Replace("'", "''");

            // 1. Kiểm tra thực tế trong tblBanGiao
            DataTable dtBG = Functions.GetDataToTable(
                "SELECT TOP 1 MaBanGiao, NgayBanGiao FROM tblBanGiao WHERE LTRIM(RTRIM(MaDonDat)) = N'" + maDonSql + "'");

            if (dtBG != null && dtBG.Rows.Count > 0)
            {
                string maBG = dtBG.Rows[0]["MaBanGiao"].ToString();
                MessageBox.Show("Đơn " + maDon + " đã được bàn giao (Mã BG: " + maBG + ").", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra chi tiết thiết bị
            if (tblChiTiet == null || tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Đơn " + maDon + " chưa có chi tiết thiết bị!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string dsChuaSanSang = "";
            foreach (DataRow row in tblChiTiet.Rows)
            {
                string maTB = row["MaTB"]?.ToString().Trim() ?? "";
                if (string.IsNullOrEmpty(maTB)) continue;

                string tt = Functions.GetFieldValues(
                    "SELECT TinhTrang FROM tblThietBi WHERE MaTB = N'" + maTB.Replace("'", "''") + "'").Trim();

                if (!string.Equals(tt, "Sẵn sàng", StringComparison.OrdinalIgnoreCase))
                {
                    dsChuaSanSang += "- " + maTB + " (" + (string.IsNullOrEmpty(tt) ? "Trống" : tt) + ")\n";
                }
            }

            if (!string.IsNullOrEmpty(dsChuaSanSang))
            {
                MessageBox.Show("Có thiết bị chưa sẵn sàng để bàn giao:\n" + dsChuaSanSang, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Đơn " + maDon + " hợp lệ, có thể bàn giao!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (cboMadon.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboMadon.Text))
            {
                MessageBox.Show("Bạn phải chọn mã đơn trước khi xác nhận bàn giao!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMadon.Focus();
                return;
            }

            if (tblChiTiet == null || tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Không có thiết bị nào trong đơn để bàn giao!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDon = cboMadon.Text.Trim().Replace("'", "''");
            DataTable dtBG = Functions.GetDataToTable(
                "SELECT TOP 1 MaBanGiao FROM tblBanGiao WHERE LTRIM(RTRIM(MaDonDat)) = N'" + maDon + "'");
            if (dtBG != null && dtBG.Rows.Count > 0)
            {
                string maBGCu = dtBG.Rows[0]["MaBanGiao"].ToString();
                MessageBox.Show(
                    "Đơn " + maDon + " đã được bàn giao trước đó (Mã phiếu: " + maBGCu + ").",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnXacNhan.Enabled = false;
                return;
            }

            foreach (DataRow row in tblChiTiet.Rows)
            {
                string maTB = row["MaTB"]?.ToString().Trim() ?? "";
                if (string.IsNullOrEmpty(maTB)) continue;

                string tt = Functions.GetFieldValues(
                    "SELECT TinhTrang FROM tblThietBi WHERE MaTB = N'" + maTB.Replace("'", "''") + "'").Trim();

                if (!string.Equals(tt, "Sẵn sàng", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Thiết bị " + maTB + " đang ở trạng thái '" + tt + "', không thể bàn giao!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string maNV = txtNhanvienbangiao.Text.Trim().Replace("'", "''");
            string ghiChu = txtGhichu.Text.Trim().Replace("'", "''");

            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên bàn giao (vd: NV01)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNhanvienbangiao.Focus();
                return;
            }

            if (!Functions.CheckKey("SELECT MaNV FROM tblTaiKhoan WHERE MaNV = N'" + maNV + "'"))
            {
                string maNVTim = Functions.GetFieldValues("SELECT MaNV FROM tblTaiKhoan WHERE TenNV = N'" + maNV + "'");
                if (!string.IsNullOrEmpty(maNVTim))
                {
                    maNV = maNVTim.Replace("'", "''");
                }
                else
                {
                    MessageBox.Show("Mã nhân viên '" + maNV + "' không tồn tại trong hệ thống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNhanvienbangiao.Focus();
                    return;
                }
            }

            if (MessageBox.Show("Xác nhận bàn giao thiết bị cho đơn " + maDon + "?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                return;

            string maBanGiao = txtMabangiao.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(maBanGiao))
            {
                MessageBox.Show("Vui lòng nhập mã bàn giao (vd: BG06)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMabangiao.Focus();
                return;
            }

            if (Functions.CheckKey("SELECT MaBanGiao FROM tblBanGiao WHERE LTRIM(RTRIM(MaBanGiao)) = N'" + maBanGiao + "'"))
            {
                MessageBox.Show("Mã bàn giao '" + maBanGiao + "' đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMabangiao.Focus();
                return;
            }
            string ngayBG = dtpNgaybangiao.Value.ToString("yyyy-MM-dd HH:mm:ss");

            string sqlInsert = "INSERT INTO tblBanGiao(MaBanGiao, MaDonDat, MaNV, NgayBanGiao, GhiChu) VALUES(" +
                               "N'" + maBanGiao + "'," +
                               "N'" + maDon + "'," +
                               "N'" + maNV + "'," +
                               "'" + ngayBG + "'," +
                               "N'" + ghiChu + "')";
            Functions.RunSql(sqlInsert);

            foreach (DataRow row in tblChiTiet.Rows)
            {
                string maTB = row["MaTB"]?.ToString().Trim() ?? "";
                if (string.IsNullOrEmpty(maTB)) continue;

                Functions.RunSql("UPDATE tblThietBi SET TinhTrang = N'Đang thuê' WHERE MaTB = N'" + maTB.Replace("'", "''") + "'");
            }

            MessageBox.Show("Xác nhận bàn giao thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            isLoading = true;
            cboMadon.SelectedIndex = -1;
            isLoading = false;

            XoaThongTinDon();
            txtNhanvienbangiao.Text = "";
            LoadDanhSachBanGiao();
            dtpNgaybangiao.Value = DateTime.Now;
            btnXacNhan.Enabled = true;
        }
        private void btnHuy_Click(object sender, EventArgs e)
        {
            isLoading = true;
            cboMadon.SelectedIndex = -1;
            isLoading = false;

            XoaThongTinDon();
            LoadDanhSachBanGiao();
            txtNhanvienbangiao.Text = "";
            dtpNgaybangiao.Value = DateTime.Now;
            cboMadon.Focus();

            txtNhanvienbangiao.Enabled = true;
            txtNhanvienbangiao.ReadOnly = false;
            btnXacNhan.Enabled = true;
            txtNhanvienbangiao.BringToFront();

            txtMabangiao.Text = "";
            txtMabangiao.ReadOnly = false;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}