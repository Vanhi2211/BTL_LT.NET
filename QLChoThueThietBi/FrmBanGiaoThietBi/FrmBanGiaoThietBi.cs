using QLChoThueThietBi.Class;
using System;
using System.Data;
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
            isLoading = false;

            txtNhanvienbangiao.Enabled = true;
            txtNhanvienbangiao.ReadOnly = false;
            txtNhanvienbangiao.BringToFront();
        }

    
        private void cboMadon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (cboMadon.SelectedValue == null || cboMadon.SelectedValue is DataRowView)
                return;

            string maDon = cboMadon.SelectedValue.ToString().Trim();
            if (string.IsNullOrEmpty(maDon))
            {
                XoaThongTinDon();
                return;
            }

            string maKH = Functions.GetFieldValues("SELECT MaKH FROM tblDonDatThue WHERE MaDonDat = N'" + maDon.Replace("'", "''") + "'");
            txtKhachhang.Text = Functions.GetFieldValues("SELECT TenKH FROM tblKhachThue WHERE MaKH = N'" + maKH.Replace("'", "''") + "'");

            string ngayThue = Functions.GetFieldValues("SELECT NgayThue FROM tblDonDatThue WHERE MaDonDat = N'" + maDon.Replace("'", "''") + "'");
            string ngayTra = Functions.GetFieldValues("SELECT NgayTra FROM tblDonDatThue WHERE MaDonDat = N'" + maDon.Replace("'", "''") + "'");

            txtNgaybatdau.Text = DateTime.TryParse(ngayThue, out DateTime dtBD) ? dtBD.ToString("dd/MM/yyyy") : "";
            txtNgayketthuc.Text = DateTime.TryParse(ngayTra, out DateTime dtKT) ? dtKT.ToString("dd/MM/yyyy") : "";

            LoadChiTietTheoMaDon(maDon);
        }

        private void XoaThongTinDon()
        {
            txtKhachhang.Text = "";
            txtNgaybatdau.Text = "";
            txtNgayketthuc.Text = "";
            txtGhichu.Text = "";
            dgridChiTietBanGiao.DataSource = null;
            tblChiTiet = null;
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
            return "BG" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            if (cboMadon.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cboMadon.Text))
            {
                MessageBox.Show("Bạn phải chọn mã đơn đặt thuê!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMadon.Focus();
                return;
            }

            string maDon = cboMadon.Text.Trim().Replace("'", "''");
            if (Functions.CheckKey("SELECT MaDonDat FROM tblBanGiao WHERE MaDonDat = N'" + maDon + "'"))
            {
                MessageBox.Show("Đơn này đã được bàn giao trước đó!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Đơn hợp lệ, có thể tiến hành bàn giao!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            string maNV = txtNhanvienbangiao.Text.Trim().Replace("'", "''");
            string ghiChu = txtGhichu.Text.Trim().Replace("'", "''");

            // Nếu người dùng nhập tên NV thay vì mã NV thì thử quy đổi sang MaNV
            if (!string.IsNullOrEmpty(maNV) && !Functions.CheckKey("SELECT MaNV FROM tblTaiKhoan WHERE MaNV = N'" + maNV + "'"))
            {
                string maNVTim = Functions.GetFieldValues("SELECT MaNV FROM tblTaiKhoan WHERE TenNV = N'" + maNV + "'");
                if (!string.IsNullOrEmpty(maNVTim))
                    maNV = maNVTim.Replace("'", "''");
            }

            if (MessageBox.Show("Xác nhận bàn giao thiết bị cho đơn " + maDon + "?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                return;

            string maBG = TaoMaBanGiao();
            string ngayBG = dtpNgaybangiao.Value.ToString("yyyy-MM-dd HH:mm:ss");
            string maNVSql = string.IsNullOrEmpty(maNV) ? "NULL" : "N'" + maNV + "'";

            string sqlInsert = "INSERT INTO tblBanGiao(MaBanGiao, MaDonDat, MaNV, NgayBanGiao, GhiChu) VALUES(" +
                               "N'" + maBG + "'," +
                               "N'" + maDon + "'," +
                               maNVSql + "," +
                               "'" + ngayBG + "'," +
                               "N'" + ghiChu + "')";

            Functions.RunSql(sqlInsert);

            foreach (DataRow row in tblChiTiet.Rows)
            {
                string maTB = row["MaTB"]?.ToString().Trim() ?? "";
                if (string.IsNullOrEmpty(maTB)) continue;

                string sqlUpdateTB = "UPDATE tblThietBi SET TinhTrang = N'Đang thuê' WHERE MaTB = N'" + maTB.Replace("'", "''") + "'";
                Functions.RunSql(sqlUpdateTB);
            }

            MessageBox.Show("Xác nhận bàn giao thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            isLoading = true;
            cboMadon.SelectedIndex = -1;
            isLoading = false;

            XoaThongTinDon();
            txtNhanvienbangiao.Text = "";
            dtpNgaybangiao.Value = DateTime.Now;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            isLoading = true;
            cboMadon.SelectedIndex = -1;
            isLoading = false;

            XoaThongTinDon();
            txtNhanvienbangiao.Text = "";
            dtpNgaybangiao.Value = DateTime.Now;
            cboMadon.Focus();

            txtNhanvienbangiao.Enabled = true;
            txtNhanvienbangiao.ReadOnly = false;
            txtNhanvienbangiao.BringToFront();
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