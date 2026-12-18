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

namespace QLChoThueThietBi.FrmNhantrathietbi
{
    public partial class FrmNhantrathietbi : Form
    {
        DataTable tblNhantra;
        bool themMoi = false;
        bool sua = false;
        public FrmNhantrathietbi()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Scale(new System.Drawing.SizeF(0.8f, 0.8f));
            this.StartPosition = FormStartPosition.CenterScreen;

        }
        private void FrmNhantrathietbi_Load(object sender, EventArgs e)
        {

            if (Functions.Conn == null ||
                Functions.Conn.State != ConnectionState.Open)
            {
                Functions.Connect();
            }
            txtMabienbantra.ReadOnly = true;
            txtManhanvien.ReadOnly = true;
            txtTenkhachhang.ReadOnly = true;
            txtMadonthue.ReadOnly = true;
            txtTiencoc.ReadOnly = true;
            txtPhitratre.ReadOnly = true;
            txtPhihuhong.ReadOnly = true;

            mskNgaybangiao.ReadOnly = true;
            mskNgayhentra.ReadOnly = true;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            btnTimkiem.Enabled = true;
            btnDong.Enabled = true;

            string sql = "SELECT MaBanGiao FROM tblBanGiao";

            Functions.FillCombo(sql, cbMabangiao,
                                "MaBanGiao", "MaBanGiao");

            cbMabangiao.SelectedIndex = -1;

            cbTinhtrangthietbi.Items.Clear();
            cbTinhtrangthietbi.Items.Add("Tốt");
            cbTinhtrangthietbi.Items.Add("Hư hỏng");

            cbTinhtrangthietbi.SelectedIndex = -1;

            Load_DataGridView();
        }
        private void Load_DataGridView()
        {
            string sql;

            sql = @"SELECT bb.MaBienBanTra,
                   bg.MaBanGiao,
                   bg.MaDonDat,
                   tb.MaTB,
                   tb.TenTB,
                   ct.GiaThietBi,
                   bb.NgayTraThucTe,
                   RTRIM(bb.TinhTrang) AS TinhTrang
            FROM tblBienBanTra bb
            INNER JOIN tblBanGiao bg
                ON bb.MaBanGiao = bg.MaBanGiao
            INNER JOIN tblChiTietThue ct
                ON bg.MaDonDat = ct.MaDonDat
            INNER JOIN tblThietBi tb
                ON ct.MaTB = tb.MaTB
            ORDER BY bb.MaBienBanTra";

            tblNhantra = Functions.GetDataToTable(sql);

            datagridviewChitietthietbitra.AutoGenerateColumns = true;
            datagridviewChitietthietbitra.DataSource = tblNhantra;

            datagridviewChitietthietbitra.Columns[0].HeaderText = "Mã biên bản trả";
            datagridviewChitietthietbitra.Columns[1].HeaderText = "Mã bàn giao";
            datagridviewChitietthietbitra.Columns[2].HeaderText = "Mã đơn thuê";
            datagridviewChitietthietbitra.Columns[3].HeaderText = "Mã thiết bị";
            datagridviewChitietthietbitra.Columns[4].HeaderText = "Tên thiết bị";
            datagridviewChitietthietbitra.Columns[5].HeaderText = "Đơn giá";
            datagridviewChitietthietbitra.Columns[6].HeaderText = "Ngày trả thực tế";
            datagridviewChitietthietbitra.Columns[7].HeaderText = "Tình trạng phiếu";

            datagridviewChitietthietbitra.Columns[5].DefaultCellStyle.Format = "N0";
            datagridviewChitietthietbitra.Columns[6].DefaultCellStyle.Format = "dd/MM/yyyy";

            datagridviewChitietthietbitra.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            datagridviewChitietthietbitra.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            datagridviewChitietthietbitra.AllowUserToAddRows = false;
            datagridviewChitietthietbitra.AllowUserToDeleteRows = false;
            datagridviewChitietthietbitra.ReadOnly = true;
            datagridviewChitietthietbitra.MultiSelect = false;
            datagridviewChitietthietbitra.RowHeadersVisible = false;
        }
        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void datagridviewChitietthietbitra_CellClick(
      object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (themMoi == true)
                return;

            // Lấy mã biên bản trả
            txtMabienbantra.Text =
                datagridviewChitietthietbitra
                .Rows[e.RowIndex].Cells[0].Value.ToString();

            // Hiển thị thông tin biên bản trả
            Load_ThongtinBienBanTra();
        }

        private void Load_ThongtinBienBanTra()
        {
            string maBienBanTra = txtMabienbantra.Text;


            // Truy vấn thông tin phiếu nhận trả
            string sql;

            sql = @"SELECT bb.MaBienBanTra,
                   bb.MaNV,
                   kh.TenKH,
                   dd.NgayTra,
                   dd.TienCoc,
                   bb.GhiChu,
                   bg.MaBanGiao,
                   bg.MaDonDat,
                   bg.NgayBanGiao,
                   bb.NgayTraThucTe,
                   RTRIM(bb.TinhTrang) AS TinhTrang,
                   bb.PhiTraTre,
                   bb.PhiHuHong
            FROM tblBienBanTra bb
            INNER JOIN tblBanGiao bg
                ON bb.MaBanGiao = bg.MaBanGiao
            INNER JOIN tblDonDatThue dd
                ON bg.MaDonDat = dd.MaDonDat
            INNER JOIN tblKhachThue kh
                ON dd.MaKH = kh.MaKH
            WHERE bb.MaBienBanTra = @MaBienBanTra";

            DataTable table = new DataTable();

            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, Functions.Conn))
            {
                da.SelectCommand.Parameters.Add(
                    "@MaBienBanTra", SqlDbType.NVarChar, 10
                ).Value = maBienBanTra;

                da.Fill(table);
            }

            if (table.Rows.Count > 0)
            {
                DataRow row = table.Rows[0];

                // Hiển thị thông tin bên trái
                txtMabienbantra.Text =
                    row["MaBienBanTra"].ToString();

                txtManhanvien.Text =
                    row["MaNV"].ToString();

                txtTenkhachhang.Text =
                    row["TenKH"].ToString();

                mskNgayhentra.Text =
                    Convert.ToDateTime(row["NgayTra"])
                    .ToString("dd/MM/yyyy");

                txtTiencoc.Text =
                    Convert.ToDecimal(row["TienCoc"])
                    .ToString("N0");

                txtGhichu.Text =
                    row["GhiChu"].ToString();

                // Hiển thị thông tin bên phải
                cbMabangiao.SelectedValue =
                    row["MaBanGiao"].ToString();

                txtMadonthue.Text =
                    row["MaDonDat"].ToString();

                mskNgaybangiao.Text =
                    Convert.ToDateTime(row["NgayBanGiao"])
                    .ToString("dd/MM/yyyy");

                mskNgaytrathucte.Text =
                    Convert.ToDateTime(row["NgayTraThucTe"])
                    .ToString("dd/MM/yyyy");

                // Hiển thị tình trạng thiết bị
                string tinhTrang = row["TinhTrang"].ToString();

                if (!cbTinhtrangthietbi.Items.Contains(tinhTrang))
                {
                    cbTinhtrangthietbi.Items.Add(tinhTrang);
                }

                cbTinhtrangthietbi.SelectedItem = tinhTrang;

                txtPhitratre.Text =
                    Convert.ToDecimal(row["PhiTraTre"])
                    .ToString("N0");

                txtPhihuhong.Text =
                    Convert.ToDecimal(row["PhiHuHong"])
                    .ToString("N0");

                // Thiết lập trạng thái các nút
                btnSua.Enabled = true;
                btnThem.Enabled = true;
                btnLuu.Enabled = false;
                btnBoqua.Enabled = false;
            }
        }
        private void ResetValues()
        {
            txtMabienbantra.Text = "";
            txtManhanvien.Text = "";
            txtTenkhachhang.Text = "";
            txtMadonthue.Text = "";
            txtTiencoc.Text = "";
            txtGhichu.Text = "";

            mskNgayhentra.Text = "";
            mskNgaybangiao.Text = "";
            mskNgaytrathucte.Text = "";

            cbMabangiao.SelectedIndex = -1;
            cbTinhtrangthietbi.SelectedIndex = -1;

            txtPhitratre.Text = "0";
            txtPhihuhong.Text = "0";
        }


        private string TaoMaBienBanTra()
        {
            string sql;
            int so;

            sql = @"SELECT ISNULL(MAX(
            TRY_CAST(SUBSTRING(MaBienBanTra, 4, 7)
            AS INT)), 0)
            FROM tblBienBanTra
            WHERE MaBienBanTra LIKE 'BBT%'";

            so = Convert.ToInt32(Functions.GetFieldValues(sql));

            return "BBT" + (so + 1).ToString("00");
        }
        private void btnThem_Click(object sender, EventArgs e)
        {

            string sql;

            // Lấy các mã bàn giao chưa nhận trả
            sql = @"SELECT MaBanGiao
            FROM tblBanGiao bg
            WHERE NOT EXISTS
            (
                SELECT 1
                FROM tblBienBanTra bb
                WHERE bb.MaBanGiao = bg.MaBanGiao
            )";

            DataTable table = Functions.GetDataToTable(sql);

            // Kiểm tra còn thiết bị cần nhận trả không
            if (table.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có phiếu bàn giao nào chưa nhận trả!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            themMoi = true;

            // Xóa thông tin cũ
            ResetValues();

            // Thay đổi trạng thái các nút
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnLuu.Enabled = true;
            btnBoqua.Enabled = true;
            btnTimkiem.Enabled = false;

            // Tự động sinh mã biên bản trả
            txtMabienbantra.Text = TaoMaBienBanTra();
            // Gán ngày trả thực tế
            mskNgaytrathucte.Text =
                DateTime.Now.ToString("dd/MM/yyyy");

            // Đổ mã bàn giao chưa trả vào ComboBox
            cbMabangiao.DataSource = table;
            cbMabangiao.ValueMember = "MaBanGiao";
            cbMabangiao.DisplayMember = "MaBanGiao";
            cbMabangiao.SelectedIndex = -1;

            // Tình trạng mặc định
            cbTinhtrangthietbi.SelectedItem = "Tốt";

            // Làm trống bảng chi tiết
            datagridviewChitietthietbitra.DataSource = null;

            cbMabangiao.Focus();
        }

        private void cbMabangiao_SelectionChangeCommitted(object sender, EventArgs e)
        {

            if (themMoi == false)
                return;

            if (cbMabangiao.SelectedIndex == -1)
                return;

            string sql;
            string maBanGiao;

            maBanGiao = cbMabangiao.SelectedValue.ToString();

            // Lấy thông tin bàn giao và đơn thuê
            sql = @"SELECT bg.MaDonDat,
                   bg.NgayBanGiao,
                   kh.TenKH,
                   dd.TienCoc,
                   CASE
                       WHEN MAX(gh.NgayTraMoi) > dd.NgayTra
                       THEN MAX(gh.NgayTraMoi)
                       ELSE dd.NgayTra
                   END AS NgayHenTra
            FROM tblBanGiao bg
            INNER JOIN tblDonDatThue dd
                ON bg.MaDonDat = dd.MaDonDat
            INNER JOIN tblKhachThue kh
                ON dd.MaKH = kh.MaKH
            LEFT JOIN tblGiaHan gh
                ON dd.MaDonDat = gh.MaDonDat
            WHERE bg.MaBanGiao = @MaBanGiao
            GROUP BY bg.MaDonDat, bg.NgayBanGiao,
                     kh.TenKH, dd.TienCoc, dd.NgayTra";

            DataTable table = new DataTable();

            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, Functions.Conn))
            {
                da.SelectCommand.Parameters.Add(
                    "@MaBanGiao", SqlDbType.NVarChar, 10
                ).Value = maBanGiao;

                da.Fill(table);
            }

            if (table.Rows.Count > 0)
            {
                DataRow row = table.Rows[0];

                txtMadonthue.Text =
                    row["MaDonDat"].ToString();

                txtTenkhachhang.Text =
                    row["TenKH"].ToString();

                txtTiencoc.Text =
                    Convert.ToDecimal(row["TienCoc"])
                    .ToString("N0");

                mskNgaybangiao.Text =
                    Convert.ToDateTime(row["NgayBanGiao"])
                    .ToString("dd/MM/yyyy");

                mskNgayhentra.Text =
                    Convert.ToDateTime(row["NgayHenTra"])
                    .ToString("dd/MM/yyyy");

                // Đặt lại phí khi đổi mã bàn giao
                txtPhitratre.Text = "0";
                txtPhihuhong.Text = "0";

                cbTinhtrangthietbi.SelectedItem = "Tốt";

                // Hiển thị danh sách thiết bị cần trả
                Load_DataGridViewChitiet();
                TinhPhiTraTre();
                TinhPhiHuHong();
            }
        }
            private void Load_DataGridViewChitiet()
        {
            string sql;

            sql = @"SELECT tb.MaTB,
                   tb.TenTB,
                   ct.GiaThietBi,
                   tb.PhiTraTre,
                   tb.PhiHuHong
            FROM tblChiTietThue ct
            INNER JOIN tblThietBi tb
                ON ct.MaTB = tb.MaTB
            WHERE ct.MaDonDat = @MaDonDat";

            DataTable table = new DataTable();

            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, Functions.Conn))
            {
                da.SelectCommand.Parameters.Add(
                    "@MaDonDat", SqlDbType.NVarChar, 10
                ).Value = txtMadonthue.Text;

                da.Fill(table);
            }
            // Thêm cột đánh dấu thiết bị hư hỏng
            table.Columns.Add("HuHong", typeof(bool));

            foreach (DataRow row in table.Rows)
            {
                row["HuHong"] = false;
            }
            // Hiển thị dữ liệu lên DataGridView
            datagridviewChitietthietbitra.DataSource = table;

            // Đặt tên các cột
            datagridviewChitietthietbitra.Columns[0].HeaderText =
                "Mã thiết bị";

            datagridviewChitietthietbitra.Columns[1].HeaderText =
                "Tên thiết bị";

            datagridviewChitietthietbitra.Columns[2].HeaderText =
                "Đơn giá";

            datagridviewChitietthietbitra.Columns[3].HeaderText =
                "Phí trả trễ/ngày";

            datagridviewChitietthietbitra.Columns[4].HeaderText =
                "Mức phí hư hỏng";

            // Định dạng tiền
            datagridviewChitietthietbitra.Columns[2]
                .DefaultCellStyle.Format = "N0";

            datagridviewChitietthietbitra.Columns[3]
                .DefaultCellStyle.Format = "N0";

            datagridviewChitietthietbitra.Columns[4]
                .DefaultCellStyle.Format = "N0";

            // Căn chỉnh độ rộng các cột
            datagridviewChitietthietbitra.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            datagridviewChitietthietbitra.Columns[1].FillWeight = 200;

            datagridviewChitietthietbitra.ReadOnly = false;

            // Khóa 5 cột thông tin thiết bị
            for (int i = 0; i < 5; i++)
            {
                datagridviewChitietthietbitra.Columns[i].ReadOnly = true;
            }

            // Cho phép tích chọn thiết bị hư hỏng
            datagridviewChitietthietbitra.Columns["HuHong"].HeaderText =
                "Hư hỏng";

            datagridviewChitietthietbitra.Columns["HuHong"].ReadOnly =
                false;
            datagridviewChitietthietbitra.AllowUserToAddRows = false;
        }
        private void TinhPhiTraTre()
        {
            DateTime ngayHenTra;
            DateTime ngayTraThucTe;

            decimal tongPhi = 0;

            if (!DateTime.TryParseExact(
                mskNgayhentra.Text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out ngayHenTra))
            {
                txtPhitratre.Text = "0";
                return;
            }

            if (!DateTime.TryParseExact(
                mskNgaytrathucte.Text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out ngayTraThucTe))
            {
                txtPhitratre.Text = "0";
                return;
            }

            // Tính số ngày trả trễ
            int soNgayTre = (ngayTraThucTe - ngayHenTra).Days;

            if (soNgayTre > 0)
            {
                foreach (DataGridViewRow row in
                    datagridviewChitietthietbitra.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    decimal phiTre = Convert.ToDecimal(
                        row.Cells["PhiTraTre"].Value);

                    tongPhi += soNgayTre * phiTre;
                }
            }

            txtPhitratre.Text = tongPhi.ToString("N0");
        }
        private void TinhPhiHuHong()
        {
            decimal tongPhi = 0;

            foreach (DataGridViewRow row in
                datagridviewChitietthietbitra.Rows)
            {
                if (row.IsNewRow)
                    continue;

                bool huHong = Convert.ToBoolean(
                    row.Cells["HuHong"].Value);

                if (huHong == true)
                {
                    decimal phiHong = Convert.ToDecimal(
                        row.Cells["PhiHuHong"].Value);

                    tongPhi += phiHong;
                }
            }

            txtPhihuhong.Text = tongPhi.ToString("N0");
        }
        private bool KiemTraDuLieu()
        {
            if (txtMabienbantra.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa có mã biên bản trả!");
                return false;
            }

            if (cbMabangiao.SelectedIndex == -1 ||
                cbMabangiao.SelectedValue == null)
            {
                MessageBox.Show("Bạn chưa chọn mã bàn giao!");
                cbMabangiao.Focus();
                return false;
            }

            if (txtManhanvien.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa có mã nhân viên!");
                return false;
            }

            if (txtMadonthue.Text.Trim() == "")
            {
                MessageBox.Show("Chưa có thông tin đơn thuê!");
                return false;
            }

            if (cbTinhtrangthietbi.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn tình trạng thiết bị!");
                cbTinhtrangthietbi.Focus();
                return false;
            }

            if (!mskNgaytrathucte.MaskCompleted)
            {
                MessageBox.Show("Bạn chưa nhập ngày trả thực tế!");
                mskNgaytrathucte.Focus();
                return false;
            }

            DateTime ngayTra;
            DateTime ngayBanGiao;

            if (!DateTime.TryParseExact(
                mskNgaytrathucte.Text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out ngayTra))
            {
                MessageBox.Show("Ngày trả thực tế không hợp lệ!");
                mskNgaytrathucte.Focus();
                return false;
            }

            if (!DateTime.TryParseExact(
                mskNgaybangiao.Text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out ngayBanGiao))
            {
                MessageBox.Show("Ngày bàn giao không hợp lệ!");
                return false;
            }

            if (ngayTra < ngayBanGiao)
            {
                MessageBox.Show(
                    "Ngày trả không được nhỏ hơn ngày bàn giao!");
                mskNgaytrathucte.Focus();
                return false;
            }

            if (ngayTra > DateTime.Today)
            {
                MessageBox.Show(
                    "Ngày trả thực tế không được lớn hơn ngày hiện tại!");
                mskNgaytrathucte.Focus();
                return false;
            }

            if (datagridviewChitietthietbitra.Rows.Count == 0 ||
                !datagridviewChitietthietbitra.Columns.Contains("HuHong"))
            {
                MessageBox.Show("Không có thiết bị cần trả!");
                return false;
            }

            if (txtGhichu.Text.Length > 250)
            {
                MessageBox.Show("Ghi chú không được quá 250 ký tự!");
                txtGhichu.Focus();
                return false;
            }

            return true;
        }

        private void mskNgaytrathucte_TextChanged(object sender, EventArgs e)
        {
           
            if (themMoi == false)
                return;

            if (!datagridviewChitietthietbitra.Columns
                .Contains("PhiTraTre"))
                return;

            TinhPhiTraTre();
        }

        private void cbTinhtrangthietbi_SelectionChangeCommitted(object sender, EventArgs e)
        {
           
            if (themMoi == false)
                return;

            if (!datagridviewChitietthietbitra.Columns
                .Contains("HuHong"))
                return;

            foreach (DataGridViewRow row in
                datagridviewChitietthietbitra.Rows)
            {
                if (row.IsNewRow)
                    continue;

                row.Cells["HuHong"].Value =
                    cbTinhtrangthietbi.Text == "Hư hỏng";
            }

            TinhPhiHuHong();
        }
        private void datagridviewChitietthietbitra_CellValueChanged(
    object sender, DataGridViewCellEventArgs e)
        {
            if (themMoi == false)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (datagridviewChitietthietbitra
                .Columns[e.ColumnIndex].Name == "HuHong")
            {
                TinhPhiHuHong();
            }
        }
        private void datagridviewChitietthietbitra_CurrentCellDirtyStateChanged(
    object sender, EventArgs e)
        {
            if (datagridviewChitietthietbitra.IsCurrentCellDirty)
            {
                datagridviewChitietthietbitra.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }
        private string LayTinhTrangChung()
        {
            int soThietBi = 0;
            int soHuHong = 0;

            foreach (DataGridViewRow row in
                datagridviewChitietthietbitra.Rows)
            {
                if (row.IsNewRow)
                    continue;

                soThietBi++;

                if (Convert.ToBoolean(
                    row.Cells["HuHong"].Value) == true)
                {
                    soHuHong++;
                }
            }

            if (soHuHong == 0)
                return "Tốt";

            if (soHuHong == soThietBi)
                return "Hư hỏng";

            return "Hư hỏng một phần";
        }
        
           private void btnLuu_Click(object sender, EventArgs e)
        {
            // Trường hợp đang sửa
            if (sua == true)
            {
                CapNhatBienBanTra();
                return;
            }

            // Trường hợp đang thêm mới
            if (themMoi == false)
                return;
            // Kiểm tra dữ liệu
            if (KiemTraDuLieu() == false)
                return;
            datagridviewChitietthietbitra.EndEdit();
            // Tính lại phí
            TinhPhiTraTre();
            TinhPhiHuHong();
            string maBBT = txtMabienbantra.Text.Trim();
            string maBG = cbMabangiao.SelectedValue.ToString();
            string maNV = txtManhanvien.Text.Trim();
            string tinhTrang = LayTinhTrangChung();
            DateTime ngayTra = DateTime.ParseExact(
                mskNgaytrathucte.Text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture);
            decimal phiTre = Convert.ToDecimal(txtPhitratre.Text);
            decimal phiHong = Convert.ToDecimal(txtPhihuhong.Text);

            DialogResult result = MessageBox.Show(
                "Bạn có muốn lưu biên bản trả thiết bị không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.No)
                return;
            try
            {
                using (SqlTransaction tran =
                    Functions.Conn.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    string sql;
                    // Kiểm tra trùng mã biên bản và bàn giao
                    sql = @"SELECT MaBienBanTra
        FROM tblBienBanTra WITH (UPDLOCK, HOLDLOCK)
        WHERE MaBienBanTra = @MaBBT
        OR MaBanGiao = @MaBG";

                    using (SqlCommand cmd =
     new SqlCommand(sql, Functions.Conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaBBT", maBBT);
                        cmd.Parameters.AddWithValue("@MaBG", maBG);

                        object ketQua = cmd.ExecuteScalar();

                        if (ketQua != null)
                        {
                            tran.Rollback();

                            MessageBox.Show(
                                "Trùng mã biên bản hoặc phiếu bàn giao đã được trả!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                    // Thêm biên bản trả
                    sql = @"INSERT INTO tblBienBanTra
                    (MaBienBanTra, MaBanGiao, MaNV,
                     NgayTraThucTe, PhiTraTre,
                     PhiHuHong, TinhTrang, GhiChu)
                    VALUES
                    (@MaBBT, @MaBG, @MaNV,
                     @NgayTra, @PhiTre,
                     @PhiHong, @TinhTrang, @GhiChu)";

                    using (SqlCommand cmd =
    new SqlCommand(sql, Functions.Conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaBBT", maBBT);
                        cmd.Parameters.AddWithValue("@MaBG", maBG);
                        cmd.Parameters.AddWithValue("@MaNV", maNV);
                        cmd.Parameters.AddWithValue("@NgayTra", ngayTra);
                        cmd.Parameters.AddWithValue("@PhiTre", phiTre);
                        cmd.Parameters.AddWithValue("@PhiHong", phiHong);
                        cmd.Parameters.AddWithValue("@TinhTrang", tinhTrang);
                        cmd.Parameters.AddWithValue("@GhiChu",
                            txtGhichu.Text.Trim());

                        if (cmd.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Không thể thêm biên bản trả!");
                        }
                    }

                    // Cập nhật tình trạng từng thiết bị
                    foreach (DataGridViewRow row in
                        datagridviewChitietthietbitra.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string maTB =
                            row.Cells["MaTB"].Value.ToString();

                        bool huHong = Convert.ToBoolean(
                            row.Cells["HuHong"].Value);
                        string trangThai;
                        if (huHong == true)
                            trangThai = "Bảo trì";
                        else
                            trangThai = "Sẵn sàng";
                        sql = @"UPDATE tblThietBi
                        SET TinhTrang = @TinhTrang
                        WHERE MaTB = @MaTB
                        AND TinhTrang = N'Đang thuê'
                        AND EXISTS
                        (
                            SELECT 1
                            FROM tblChiTietThue ct
                            INNER JOIN tblBanGiao bg
                            ON ct.MaDonDat = bg.MaDonDat
                            WHERE bg.MaBanGiao = @MaBG
                            AND ct.MaTB = @MaTB
                        )";

                        using (SqlCommand cmd =
      new SqlCommand(sql, Functions.Conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@TinhTrang", trangThai);
                            cmd.Parameters.AddWithValue("@MaTB", maTB);
                            cmd.Parameters.AddWithValue("@MaBG", maBG);

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new Exception(
                                    "Không thể cập nhật tình trạng thiết bị "
                                    + maTB + "!");
                            }
                        }
                    }
                        // Xác nhận lưu dữ liệu
                        tran.Commit();
                    }
                }
                
            

            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lưu dữ liệu thất bại: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Lưu biên bản trả thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            themMoi = false;

            // Khôi phục danh sách mã bàn giao
            Functions.FillCombo(
                "SELECT MaBanGiao FROM tblBanGiao",
                cbMabangiao,
                "MaBanGiao",
                "MaBanGiao");

            ResetValues();

            Load_DataGridView();

            // Khôi phục trạng thái các nút
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            btnTimkiem.Enabled = true;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMabienbantra.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn biên bản cần sửa!",
                    "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Kiểm tra biên bản đã lập hóa đơn chưa
            string sql;

            sql = @"SELECT COUNT(*) FROM tblThanhToan
            WHERE MaBienBanTra = @MaBBT";

            using (SqlCommand cmd =
                new SqlCommand(sql, Functions.Conn))
            {
                cmd.Parameters.AddWithValue(
                    "@MaBBT", txtMabienbantra.Text);

                int dem = Convert.ToInt32(cmd.ExecuteScalar());

                if (dem > 0)
                {
                    MessageBox.Show(
                        "Biên bản đã lập hóa đơn, không được sửa!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            sua = true;
            themMoi = false;

            // Thiết lập trạng thái các nút
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnLuu.Enabled = true;
            btnBoqua.Enabled = true;
            btnTimkiem.Enabled = false;

            // Khóa thông tin không được sửa
            cbMabangiao.Enabled = false;
            cbTinhtrangthietbi.Enabled = false;
            mskNgaytrathucte.ReadOnly = true;

            datagridviewChitietthietbitra.Enabled = false;

            // Cho phép sửa ghi chú
            txtGhichu.ReadOnly = false;
            txtGhichu.Focus();
        }
        private void CapNhatBienBanTra()
        {
            if (txtGhichu.Text.Length > 250)
            {
                MessageBox.Show("Ghi chú không được quá 250 ký tự!");
                txtGhichu.Focus();
                return;
            }

            string sql;

            sql = @"UPDATE tblBienBanTra
            SET GhiChu = @GhiChu
            WHERE MaBienBanTra = @MaBBT
            AND NOT EXISTS
            (
                SELECT 1 FROM tblThanhToan
                WHERE MaBienBanTra = @MaBBT
            )";

            try
            {
                using (SqlCommand cmd =
                    new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@GhiChu",
                        txtGhichu.Text.Trim());

                    cmd.Parameters.AddWithValue("@MaBBT",
                        txtMabienbantra.Text);

                    int ketQua = cmd.ExecuteNonQuery();

                    if (ketQua == 0)
                    {
                        MessageBox.Show(
                            "Biên bản không tồn tại hoặc đã lập hóa đơn!");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
                return;
            }

            MessageBox.Show("Cập nhật thành công!",
                "Thông báo", MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            sua = false;

            cbMabangiao.Enabled = true;
            cbTinhtrangthietbi.Enabled = true;
            mskNgaytrathucte.ReadOnly = false;

            datagridviewChitietthietbitra.Enabled = true;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            btnTimkiem.Enabled = true;

            ResetValues();
            Load_DataGridView();
        }
        private void btnBoqua_Click(object sender, EventArgs e)
        {

        
            themMoi = false;
            sua = false;

            
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
            btnBoqua.Enabled = false;
            btnTimkiem.Enabled = true;
            btnDong.Enabled = true;

            
            cbMabangiao.Enabled = true;
            cbTinhtrangthietbi.Enabled = true;
            mskNgaytrathucte.ReadOnly = false;

            datagridviewChitietthietbitra.Enabled = true;

            
            Functions.FillCombo(
                "SELECT MaBanGiao FROM tblBanGiao",
                cbMabangiao,
                "MaBanGiao",
                "MaBanGiao");

            
            ResetValues();

            Load_DataGridView();
        }
        private void btnTimkiem_Click(object sender, EventArgs e)
        {
        string tuKhoa;
            string sql;
            // Nhập từ khóa tìm kiếm
            tuKhoa = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập mã biên bản trả, mã bàn giao, mã đơn thuê,"
                + " tên khách hàng hoặc tên thiết bị:",
                "Tìm kiếm biên bản trả",
                "");
            // Nếu không nhập thì hiển thị lại toàn bộ dữ liệu
            if (tuKhoa.Trim() == "")
            {
                ResetValues();
                Load_DataGridView();
                btnSua.Enabled = false;
                return;
            }
            // Câu lệnh tìm kiếm
            sql = @"SELECT bb.MaBienBanTra,
                   bg.MaBanGiao,
                   bg.MaDonDat,
                   tb.MaTB,
                   tb.TenTB,
                   ct.GiaThietBi,
                   bb.NgayTraThucTe,
                   RTRIM(bb.TinhTrang) AS TinhTrang
            FROM tblBienBanTra bb
            INNER JOIN tblBanGiao bg
                ON bb.MaBanGiao = bg.MaBanGiao
            INNER JOIN tblDonDatThue dd
                ON bg.MaDonDat = dd.MaDonDat
            INNER JOIN tblKhachThue kh
                ON dd.MaKH = kh.MaKH
            INNER JOIN tblChiTietThue ct
                ON bg.MaDonDat = ct.MaDonDat
            INNER JOIN tblThietBi tb
                ON ct.MaTB = tb.MaTB
            WHERE bb.MaBienBanTra LIKE @TuKhoa
               OR bg.MaBanGiao LIKE @TuKhoa
               OR bg.MaDonDat LIKE @TuKhoa
               OR kh.TenKH LIKE @TuKhoa
               OR tb.TenTB LIKE @TuKhoa
            ORDER BY bb.MaBienBanTra";

            tblNhantra = new DataTable();
            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, Functions.Conn))
            {
                da.SelectCommand.Parameters.AddWithValue(
                    "@TuKhoa", "%" + tuKhoa.Trim() + "%");

                da.Fill(tblNhantra);
            }
            // Kiểm tra kết quả
            if (tblNhantra.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy dữ liệu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Load_DataGridView();
                ResetValues();
                btnSua.Enabled = false;
                return;
            }
            // Hiển thị kết quả tìm kiếm
            datagridviewChitietthietbitra.DataSource = tblNhantra;
            ResetValues();
            btnSua.Enabled = false;
            btnBoqua.Enabled = true;
            MessageBox.Show("Tìm thấy " + tblNhantra.Rows.Count
                + " dòng dữ liệu!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có muốn đóng Form nhận trả thiết bị không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }  
    }
    }
    
    
    

    

