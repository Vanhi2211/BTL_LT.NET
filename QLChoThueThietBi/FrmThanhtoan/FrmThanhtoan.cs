using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QLChoThueThietBi.Class;
using COMExcel = Microsoft.Office.Interop.Excel;

namespace QLChoThueThietBi.FrmThanhtoan
{
    public partial class FrmThanhtoan : Form
    {
        DataTable tblThanhtoan;
        bool themMoi = false;
        bool sua = false;
        decimal phiGiaHan = 0;
        decimal phiTraTre = 0;
        decimal phiHuHong = 0;
        decimal tienCoc = 0;
        decimal tongTienGoc = 0;
        decimal tongPhuPhi = 0;
        decimal soTienCanThanhToan = 0;
        public FrmThanhtoan()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            this.Scale(new System.Drawing.SizeF(0.8f, 0.8f));
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FrmThanhtoan_Load(object sender, EventArgs e)
        {
            if (Functions.Conn == null ||
        Functions.Conn.State != ConnectionState.Open)
            {
                Functions.Connect();
            }

            // Khóa các ô thông tin tự động
            txtMathanhtoan.ReadOnly = true;
            txtMakhachhang.ReadOnly = true;
            txtTenkhachhang.ReadOnly = true;
            txtTongtiengoc.ReadOnly = true;
            txtTiencockhautru.ReadOnly = true;
            txtTongphuphi.ReadOnly = true;
            txtSotiencanthanhtoan.ReadOnly = true;

            // Thiết lập trạng thái các nút
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnThanhtoan.Enabled = false;
            btnInhoadon.Enabled = false;
            btnLammoi.Enabled = true;
            btnDong.Enabled = true;

            string sql;

            // Đổ dữ liệu mã nhân viên
            sql = "SELECT MaNV FROM tblTaiKhoan";

            Functions.FillCombo(sql, cbManhanvien,
                "MaNV", "MaNV");

            cbManhanvien.SelectedIndex = -1;

            // Đổ dữ liệu mã biên bản trả
            sql = "SELECT MaBienBanTra FROM tblBienBanTra";

            Functions.FillCombo(sql, cbMabienbantra,
                "MaBienBanTra", "MaBienBanTra");

            cbMabienbantra.SelectedIndex = -1;

            // Đổ dữ liệu mã đơn thuê
            sql = "SELECT MaDonDat FROM tblDonDatThue";

            Functions.FillCombo(sql, cbMadonthue,
                "MaDonDat", "MaDonDat");

            cbMadonthue.SelectedIndex = -1;

            // Khởi tạo hình thức thanh toán
            cbHinhthucthanhtoan.Items.Clear();
            cbHinhthucthanhtoan.Items.Add("Tiền mặt");
            cbHinhthucthanhtoan.Items.Add("Chuyển khoản");

            cbHinhthucthanhtoan.SelectedIndex = -1;

            // Khởi tạo trạng thái thanh toán
            cbTrangthai.Items.Clear();
            cbTrangthai.Items.Add("Chưa thanh toán");
            cbTrangthai.Items.Add("Đã thanh toán");

            cbTrangthai.SelectedIndex = -1;

            // Khóa các ô khi chưa thêm hoặc sửa
            cbManhanvien.Enabled = false;
            cbMabienbantra.Enabled = false;
            cbMadonthue.Enabled = false;
            cbHinhthucthanhtoan.Enabled = false;
            cbTrangthai.Enabled = false;
            mskNgaythanhtoan.ReadOnly = true;

            // Hiển thị dữ liệu
            Load_DataGridView();
        }
        private void Load_DataGridView()
        {
            string sql;

            sql = @"SELECT tt.MaThanhToan,
                   tt.MaBienBanTra,
                   tt.MaDonDat,
                   tt.MaNV,
                   kh.TenKH,
                   tt.NgayThanhToan,
                   tt.TongTienGoc,
                   tt.TongPhuPhi,
                   tt.TienCocTru,
                   (tt.TongTienGoc + tt.TongPhuPhi
                   - tt.TienCocTru) AS SoTienCanThanhToan,
                   tt.HinhThucThanhToan,
                   tt.TrangThai
            FROM tblThanhToan tt
            INNER JOIN tblDonDatThue dd
                ON tt.MaDonDat = dd.MaDonDat
            INNER JOIN tblKhachThue kh
                ON dd.MaKH = kh.MaKH
            ORDER BY tt.MaThanhToan";

            tblThanhtoan = Functions.GetDataToTable(sql);

            datagridviewChitiettienthuethietbi.AutoGenerateColumns = true;

            datagridviewChitiettienthuethietbi.DataSource =
                tblThanhtoan;

            // Đặt tên các cột
            datagridviewChitiettienthuethietbi.Columns[0].HeaderText =
                "Mã thanh toán";

            datagridviewChitiettienthuethietbi.Columns[1].HeaderText =
                "Mã biên bản trả";

            datagridviewChitiettienthuethietbi.Columns[2].HeaderText =
                "Mã đơn thuê";

            datagridviewChitiettienthuethietbi.Columns[3].HeaderText =
                "Mã nhân viên";

            datagridviewChitiettienthuethietbi.Columns[4].HeaderText =
                "Tên khách hàng";

            datagridviewChitiettienthuethietbi.Columns[5].HeaderText =
                "Ngày thanh toán";

            datagridviewChitiettienthuethietbi.Columns[6].HeaderText =
                "Tổng tiền gốc";

            datagridviewChitiettienthuethietbi.Columns[7].HeaderText =
                "Tổng phụ phí";

            datagridviewChitiettienthuethietbi.Columns[8].HeaderText =
                "Tiền cọc";

            datagridviewChitiettienthuethietbi.Columns[9].HeaderText =
                "Số tiền cần thanh toán";

            datagridviewChitiettienthuethietbi.Columns[10].HeaderText =
                "Hình thức thanh toán";

            datagridviewChitiettienthuethietbi.Columns[11].HeaderText =
                "Trạng thái";

            // Định dạng ngày thanh toán
            datagridviewChitiettienthuethietbi.Columns[5]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            // Định dạng các cột tiền
            for (int i = 6; i <= 9; i++)
            {
                datagridviewChitiettienthuethietbi.Columns[i]
                    .DefaultCellStyle.Format = "N0";
            }

            // Ẩn một số cột đã có trên Form
            datagridviewChitiettienthuethietbi.Columns[1].Visible = false;
            datagridviewChitiettienthuethietbi.Columns[3].Visible = false;
            datagridviewChitiettienthuethietbi.Columns[10].Visible = false;

            // Căn chỉnh DataGridView
            datagridviewChitiettienthuethietbi.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            datagridviewChitiettienthuethietbi.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            datagridviewChitiettienthuethietbi.AllowUserToAddRows = false;
            datagridviewChitiettienthuethietbi.AllowUserToDeleteRows = false;
            datagridviewChitiettienthuethietbi.ReadOnly = true;
            datagridviewChitiettienthuethietbi.MultiSelect = false;
            datagridviewChitiettienthuethietbi.RowHeadersVisible = false;
        }

        private void datagridviewChitiettienthuethietbi_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0)
                return;

            if (themMoi == true || sua == true)
                return;

            // Lấy mã thanh toán của dòng được chọn
            txtMathanhtoan.Text =
                datagridviewChitiettienthuethietbi
                .Rows[e.RowIndex]
                .Cells["MaThanhToan"]
                .Value.ToString();

            // Hiển thị thông tin hóa đơn
            Load_ThongtinHD();
        }
        private void Load_ThongtinHD()
        {
            string sql;

            sql = @"SELECT tt.MaThanhToan,
                   tt.MaNV,
                   tt.NgayThanhToan,
                   tt.HinhThucThanhToan,
                   tt.MaBienBanTra,
                   tt.MaDonDat,
                   dd.MaKH,
                   kh.TenKH,
                   tt.TongTienGoc,
                   tt.TongPhuPhi,
                   tt.TienCocTru,
                   tt.TrangThai
            FROM tblThanhToan tt
            INNER JOIN tblDonDatThue dd
                ON tt.MaDonDat = dd.MaDonDat
            INNER JOIN tblKhachThue kh
                ON dd.MaKH = kh.MaKH
            WHERE tt.MaThanhToan = @MaTT";

            DataTable table = new DataTable();

            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, Functions.Conn))
            {
                da.SelectCommand.Parameters.Add(
                    "@MaTT", SqlDbType.NVarChar, 10
                ).Value = txtMathanhtoan.Text.Trim();

                da.Fill(table);
            }

            if (table.Rows.Count == 0)
            {
                ResetValues();

                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnThanhtoan.Enabled = false;
                btnInhoadon.Enabled = false;

                MessageBox.Show("Không tìm thấy hóa đơn!");
                return;
            }

            DataRow row = table.Rows[0];

            // Hiển thị thông tin hóa đơn
            cbManhanvien.SelectedValue =
                row["MaNV"].ToString();

            mskNgaythanhtoan.Text =
                Convert.ToDateTime(row["NgayThanhToan"])
                .ToString("dd/MM/yyyy");

            cbHinhthucthanhtoan.SelectedItem =
                row["HinhThucThanhToan"].ToString().Trim();

            cbMabienbantra.SelectedValue =
                row["MaBienBanTra"].ToString();

            cbMadonthue.SelectedValue =
                row["MaDonDat"].ToString();

            txtMakhachhang.Text =
                row["MaKH"].ToString();

            txtTenkhachhang.Text =
                row["TenKH"].ToString();

            // Lấy thông tin thanh toán
            tongTienGoc = Convert.ToDecimal(
                row["TongTienGoc"]);

            tongPhuPhi = Convert.ToDecimal(
                row["TongPhuPhi"]);

            tienCoc = Convert.ToDecimal(
                row["TienCocTru"]);

            // Tính số tiền cần thanh toán
            soTienCanThanhToan =
                tongTienGoc + tongPhuPhi - tienCoc;

            // Hiển thị thông tin thanh toán
            txtTongtiengoc.Text =
                tongTienGoc.ToString("N0");

            txtTongphuphi.Text =
                tongPhuPhi.ToString("N0");

            txtTiencockhautru.Text =
                tienCoc.ToString("N0");

            txtSotiencanthanhtoan.Text =
                soTienCanThanhToan.ToString("N0");

            cbTrangthai.SelectedItem =
                row["TrangThai"].ToString().Trim();

            // Thiết lập trạng thái các nút
            btnThem.Enabled = true;
            btnLammoi.Enabled = true;
            btnDong.Enabled = true;

            if (cbTrangthai.Text == "Đã thanh toán")
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnThanhtoan.Enabled = false;
                btnInhoadon.Enabled = true;
            }
            else if (cbTrangthai.Text == "Chưa thanh toán")
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
                btnThanhtoan.Enabled = true;
                btnInhoadon.Enabled = false;
            }
            else
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnThanhtoan.Enabled = false;
                btnInhoadon.Enabled = false;
            }
        }
        private void ResetValues()
        {
            // Xóa thông tin hóa đơn
            txtMathanhtoan.Text = "";
            cbManhanvien.SelectedIndex = -1;
            mskNgaythanhtoan.Text = "";
            cbHinhthucthanhtoan.SelectedIndex = -1;

            cbMabienbantra.SelectedIndex = -1;
            cbMadonthue.SelectedIndex = -1;
            txtMakhachhang.Text = "";
            txtTenkhachhang.Text = "";

            // Xóa thông tin thanh toán
            txtTongtiengoc.Text = "0";
            txtTongphuphi.Text = "0";
            txtTiencockhautru.Text = "0";
            txtSotiencanthanhtoan.Text = "0";

            cbTrangthai.SelectedIndex = -1;
        }
        private string TaoMaThanhToan()
        {
            string sql;
            int so;

            sql = @"SELECT ISNULL(MAX(
            TRY_CAST(SUBSTRING(MaThanhToan, 3, 8)
            AS INT)), 0)
            FROM tblThanhToan
            WHERE MaThanhToan LIKE 'TT%'";

            so = Convert.ToInt32(Functions.GetFieldValues(sql));

            return "TT" + (so + 1).ToString("00");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string sql;

            // Lấy các biên bản trả chưa lập hóa đơn
            sql = @"SELECT bb.MaBienBanTra
            FROM tblBienBanTra bb
            WHERE NOT EXISTS
            (
                SELECT 1
                FROM tblThanhToan tt
                WHERE tt.MaBienBanTra = bb.MaBienBanTra
            )";

            DataTable table = Functions.GetDataToTable(sql);

            // Kiểm tra biên bản chưa lập hóa đơn
            if (table.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không có biên bản trả nào chưa lập hóa đơn!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }
            // Chuyển sang chế độ thêm mới
            themMoi = true;
            sua = false;

            // Xóa thông tin cũ
            ResetValues();

            // Thiết lập trạng thái các nút
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnThanhtoan.Enabled = true;
            btnInhoadon.Enabled = false;
            btnLammoi.Enabled = true;
            btnDong.Enabled = true;


            txtMathanhtoan.Text = TaoMaThanhToan();

            // Lấy ngày thanh toán hiện tại
            mskNgaythanhtoan.Text =
                DateTime.Now.ToString("dd/MM/yyyy");

            // Đổ dữ liệu biên bản chưa lập hóa đơn
            cbMabienbantra.DataSource = table;
            cbMabienbantra.ValueMember = "MaBienBanTra";
            cbMabienbantra.DisplayMember = "MaBienBanTra";

            cbMabienbantra.SelectedIndex = -1;

            // Cho phép nhập thông tin
            cbMabienbantra.Enabled = true;
            cbHinhthucthanhtoan.Enabled = true;
            mskNgaythanhtoan.ReadOnly = false;

            // Khóa các thông tin tự động
            cbManhanvien.Enabled = false;
            cbMadonthue.Enabled = false;
            cbTrangthai.Enabled = false;

            // Thiết lập giá trị mặc định
            cbTrangthai.SelectedItem = "Chưa thanh toán";
            cbHinhthucthanhtoan.SelectedItem = "Tiền mặt";

            // Xóa dữ liệu bảng hiện tại
            datagridviewChitiettienthuethietbi.DataSource = null;

            cbMabienbantra.Focus();
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            themMoi = false;
            sua = false;
            btnThanhtoan.Text = "Thanh toán";

            datagridviewChitiettienthuethietbi.Enabled = true;
            // Khôi phục trạng thái các nút
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnThanhtoan.Enabled = false;
            btnInhoadon.Enabled = false;
            btnLammoi.Enabled = true;
            btnDong.Enabled = true;

            // Khóa các ô nhập liệu
            cbManhanvien.Enabled = false;
            cbMabienbantra.Enabled = false;
            cbMadonthue.Enabled = false;
            cbHinhthucthanhtoan.Enabled = false;
            cbTrangthai.Enabled = false;

            mskNgaythanhtoan.ReadOnly = true;

            // Nạp lại danh sách mã biên bản trả
            Functions.FillCombo(
                "SELECT MaBienBanTra FROM tblBienBanTra",
                cbMabienbantra,
                "MaBienBanTra",
                "MaBienBanTra");

            // Nạp lại danh sách mã đơn thuê
            Functions.FillCombo(
                "SELECT MaDonDat FROM tblDonDatThue",
                cbMadonthue,
                "MaDonDat",
                "MaDonDat");

            // Xóa thông tin trên Form
            ResetValues();

            // Hiển thị lại danh sách hóa đơn
            Load_DataGridView();
        }

        private void cbMabienbantra_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (themMoi == false)
                return;

            if (cbMabienbantra.SelectedIndex == -1)
                return;

            string sql;
            string maBienBanTra;

            maBienBanTra = cbMabienbantra.SelectedValue.ToString();

            // Xóa thông tin của biên bản đã chọn trước đó
            cbMadonthue.SelectedIndex = -1;
            txtMakhachhang.Text = "";
            txtTenkhachhang.Text = "";

            txtTiencockhautru.Text = "0";
            txtTongtiengoc.Text = "0";
            txtTongphuphi.Text = "0";
            txtSotiencanthanhtoan.Text = "0";

            datagridviewChitiettienthuethietbi.DataSource = null;

            phiGiaHan = 0;
            phiTraTre = 0;
            phiHuHong = 0;
            tienCoc = 0;
            tongTienGoc = 0;
            tongPhuPhi = 0;
            soTienCanThanhToan = 0;

            // Lấy thông tin biên bản trả và đơn thuê
            sql = @"SELECT bg.MaDonDat,
                   dd.MaKH,
                   kh.TenKH,
                   dd.TienCoc,
                   bb.PhiTraTre,
                   bb.PhiHuHong,
                   ISNULL(
                       (SELECT SUM(gh.PhiGiaHan)
                        FROM tblGiaHan gh
                        WHERE gh.MaDonDat = dd.MaDonDat),
                       0
                   ) AS PhiGiaHan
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

                // Hiển thị thông tin đơn thuê
                cbMadonthue.SelectedValue =
                    row["MaDonDat"].ToString();

                txtMakhachhang.Text =
                    row["MaKH"].ToString();

                txtTenkhachhang.Text =
                    row["TenKH"].ToString();

                // Lấy tiền cọc
                tienCoc = Convert.ToDecimal(row["TienCoc"]);

                txtTiencockhautru.Text =
                    tienCoc.ToString("N0");

                // Lấy các khoản phụ phí
                phiTraTre = Convert.ToDecimal(row["PhiTraTre"]);

                phiHuHong = Convert.ToDecimal(row["PhiHuHong"]);

                phiGiaHan = Convert.ToDecimal(row["PhiGiaHan"]);

                // Tính tổng phụ phí
                tongPhuPhi = phiTraTre + phiHuHong + phiGiaHan;

                txtTongphuphi.Text =
                    tongPhuPhi.ToString("N0");

                // Hiển thị chi tiết tiền thuê thiết bị
                Load_DataGridViewChitiet();
            }
        }
        private void Load_DataGridViewChitiet()
        {
            if (cbMadonthue.SelectedValue == null)
                return;

            string sql;

            sql = @"SELECT tb.MaTB,
                   tb.TenTB,
                   dd.NgayThue,
                   ISNULL(gh.NgayTraBanDau,
                          dd.NgayTra) AS NgayHenTra,
                   ct.GiaThietBi
            FROM tblChiTietThue ct
            INNER JOIN tblThietBi tb
                ON ct.MaTB = tb.MaTB
            INNER JOIN tblDonDatThue dd
                ON ct.MaDonDat = dd.MaDonDat
            LEFT JOIN
            (
                SELECT MaDonDat,
                       MIN(NgayTraBanDau) AS NgayTraBanDau
                FROM tblGiaHan
                GROUP BY MaDonDat
            ) gh
                ON dd.MaDonDat = gh.MaDonDat
            WHERE ct.MaDonDat = @MaDonDat";

            DataTable table = new DataTable();

            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, Functions.Conn))
            {
                da.SelectCommand.Parameters.Add(
                    "@MaDonDat", SqlDbType.NVarChar, 10
                ).Value = cbMadonthue.SelectedValue.ToString();

                da.Fill(table);
            }

            if (table.Rows.Count == 0)
            {
                MessageBox.Show("Đơn thuê không có thiết bị!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Thêm cột số ngày và thành tiền
            table.Columns.Add("SoNgayThue", typeof(int));
            table.Columns.Add("ThanhTien", typeof(decimal));

            tongTienGoc = 0;

            // Tính tiền từng thiết bị
            foreach (DataRow row in table.Rows)
            {
                DateTime ngayThue =
                    Convert.ToDateTime(row["NgayThue"]);

                DateTime ngayHenTra =
                    Convert.ToDateTime(row["NgayHenTra"]);

                int soNgayThue =
                    (ngayHenTra.Date - ngayThue.Date).Days;

                if (soNgayThue < 0)
                {
                    MessageBox.Show("Ngày hẹn trả không hợp lệ!");
                    tongTienGoc = 0;
                    return;
                }

                // Thuê trong ngày tính 1 ngày
                if (soNgayThue == 0)
                    soNgayThue = 1;

                decimal donGia =
                    Convert.ToDecimal(row["GiaThietBi"]);

                decimal thanhTien = soNgayThue * donGia;

                row["SoNgayThue"] = soNgayThue;
                row["ThanhTien"] = thanhTien;

                tongTienGoc += thanhTien;
            }

            // Hiển thị dữ liệu
            datagridviewChitiettienthuethietbi.DataSource = table;

            // Đặt tên các cột
            datagridviewChitiettienthuethietbi.Columns[0].HeaderText =
                "Mã thiết bị";

            datagridviewChitiettienthuethietbi.Columns[1].HeaderText =
                "Tên thiết bị";

            datagridviewChitiettienthuethietbi.Columns[2].HeaderText =
                "Ngày thuê";

            datagridviewChitiettienthuethietbi.Columns[3].HeaderText =
                "Ngày hẹn trả gốc";

            datagridviewChitiettienthuethietbi.Columns[4].HeaderText =
                "Đơn giá";

            datagridviewChitiettienthuethietbi.Columns[5].HeaderText =
                "Số ngày thuê";

            datagridviewChitiettienthuethietbi.Columns[6].HeaderText =
                "Thành tiền";

            // Hiển thị đầy đủ các cột
            for (int i = 0; i < 7; i++)
            {
                datagridviewChitiettienthuethietbi.Columns[i]
                    .Visible = true;
            }

            // Định dạng ngày tháng
            datagridviewChitiettienthuethietbi.Columns[2]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            datagridviewChitiettienthuethietbi.Columns[3]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            // Định dạng tiền
            datagridviewChitiettienthuethietbi.Columns[4]
                .DefaultCellStyle.Format = "N0";

            datagridviewChitiettienthuethietbi.Columns[6]
                .DefaultCellStyle.Format = "N0";

            // Căn chỉnh bảng
            datagridviewChitiettienthuethietbi.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            datagridviewChitiettienthuethietbi.Columns[1]
                .FillWeight = 180;

            datagridviewChitiettienthuethietbi.ReadOnly = true;

            datagridviewChitiettienthuethietbi.AllowUserToAddRows =
                false;

            // Hiển thị tổng tiền gốc
            txtTongtiengoc.Text = tongTienGoc.ToString("N0");

            // Tính số tiền cần thanh toán
            TinhTienThanhToan();
        }
        private void TinhTienThanhToan()
        {
            // Tính tổng phụ phí
            tongPhuPhi = phiTraTre + phiHuHong + phiGiaHan;

            // Tính số tiền cần thanh toán
            soTienCanThanhToan =
                tongTienGoc + tongPhuPhi - tienCoc;

            // Hiển thị kết quả
            txtTongtiengoc.Text =
                tongTienGoc.ToString("N0");

            txtTongphuphi.Text =
                tongPhuPhi.ToString("N0");

            txtTiencockhautru.Text =
                tienCoc.ToString("N0");

            txtSotiencanthanhtoan.Text =
                soTienCanThanhToan.ToString("N0");
        }
        private bool KiemTraDuLieu()
        {
            if (txtMathanhtoan.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa có mã thanh toán!");
                return false;
            }

            if (cbMabienbantra.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn mã biên bản trả!");
                cbMabienbantra.Focus();
                return false;
            }

            if (cbMadonthue.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa có mã đơn thuê!");
                return false;
            }

            if (cbManhanvien.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa có mã nhân viên!");
                return false;
            }

            if (txtMakhachhang.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa có thông tin khách hàng!");
                return false;
            }

            if (cbHinhthucthanhtoan.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn hình thức thanh toán!");
                cbHinhthucthanhtoan.Focus();
                return false;
            }

            if (!mskNgaythanhtoan.MaskCompleted)
            {
                MessageBox.Show("Bạn chưa nhập ngày thanh toán!");
                mskNgaythanhtoan.Focus();
                return false;
            }

            DateTime ngayThanhToan;

            if (!DateTime.TryParseExact(
                mskNgaythanhtoan.Text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out ngayThanhToan))
            {
                MessageBox.Show("Ngày thanh toán không hợp lệ!");
                mskNgaythanhtoan.Focus();
                return false;
            }

            if (ngayThanhToan > DateTime.Today)
            {
                MessageBox.Show(
                    "Ngày thanh toán không được lớn hơn ngày hiện tại!");

                mskNgaythanhtoan.Focus();
                return false;
            }

            if (themMoi == true &&
                (datagridviewChitiettienthuethietbi.Rows.Count == 0 ||
                !datagridviewChitiettienthuethietbi.Columns
                    .Contains("ThanhTien")))
            {
                MessageBox.Show("Không có thiết bị cần thanh toán!");
                return false;
            }

            return true;
        }
        
        private bool LuuHoaDon(string trangThai)
        {
            string sql;

            sql = @"INSERT INTO tblThanhToan
            (MaThanhToan, MaBienBanTra, MaNV,
             TongTienGoc, TongPhuPhi, TienCocTru,
             NgayThanhToan, TrangThai,
             HinhThucThanhToan, MaDonDat)

            SELECT @MaTT, @MaBBT, @MaNV,
                   @TongTienGoc, @TongPhuPhi, @TienCocTru,
                   @NgayThanhToan, @TrangThai,
                   @HinhThucThanhToan, @MaDonDat

            WHERE NOT EXISTS
            (
                SELECT 1
                FROM tblThanhToan WITH (UPDLOCK, HOLDLOCK)
                WHERE MaThanhToan = @MaTT
                OR MaBienBanTra = @MaBBT
                OR MaDonDat = @MaDonDat
            )
            AND EXISTS
            (
                SELECT 1
                FROM tblBienBanTra bb
                INNER JOIN tblBanGiao bg
                    ON bb.MaBanGiao = bg.MaBanGiao
                WHERE bb.MaBienBanTra = @MaBBT
                AND bg.MaDonDat = @MaDonDat
                AND CAST(bb.NgayTraThucTe AS DATE)
                    <= @NgayThanhToan
            )";

            DateTime ngayThanhToan = DateTime.ParseExact(
                mskNgaythanhtoan.Text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture);

            using (SqlCommand cmd =
    new SqlCommand(sql, Functions.Conn))
            {
                cmd.Parameters.AddWithValue("@MaTT",
                    txtMathanhtoan.Text.Trim());

                cmd.Parameters.AddWithValue("@MaBBT",
                    cbMabienbantra.SelectedValue.ToString());

                cmd.Parameters.AddWithValue("@MaNV",
                    cbManhanvien.SelectedValue.ToString());

                cmd.Parameters.AddWithValue("@TongTienGoc",
                    tongTienGoc);

                cmd.Parameters.AddWithValue("@TongPhuPhi",
                    tongPhuPhi);

                cmd.Parameters.AddWithValue("@TienCocTru",
                    tienCoc);

                cmd.Parameters.AddWithValue("@NgayThanhToan",
                    ngayThanhToan);

                cmd.Parameters.AddWithValue("@TrangThai",
                    trangThai);

                cmd.Parameters.AddWithValue("@HinhThucThanhToan",
                    cbHinhthucthanhtoan.Text);

                cmd.Parameters.AddWithValue("@MaDonDat",
                    cbMadonthue.SelectedValue.ToString());

                int ketQua = cmd.ExecuteNonQuery();

                return ketQua == 1;
            }
        }
        
        private bool CapNhatThanhToan()
        {
            string sql;

            sql = @"UPDATE tblThanhToan
            SET TrangThai = N'Đã thanh toán',
                NgayThanhToan = @NgayThanhToan,
                HinhThucThanhToan = @HinhThuc,
                MaNV = @MaNV
            WHERE MaThanhToan = @MaTT
            AND MaBienBanTra = @MaBBT
            AND MaDonDat = @MaDonDat
            AND TrangThai = N'Chưa thanh toán'
            AND TongTienGoc = @TongTienGoc
            AND TongPhuPhi = @TongPhuPhi
            AND TienCocTru = @TienCoc
            AND EXISTS
            (
                SELECT 1
                FROM tblBienBanTra bb
                WHERE bb.MaBienBanTra = @MaBBT
                AND CAST(bb.NgayTraThucTe AS DATE)
                    <= @NgayThanhToan
            )";

            using (SqlCommand cmd =
    new SqlCommand(sql, Functions.Conn))
            {
                cmd.Parameters.AddWithValue("@MaTT",
                    txtMathanhtoan.Text.Trim());

                cmd.Parameters.AddWithValue("@MaBBT",
                    cbMabienbantra.SelectedValue.ToString());

                cmd.Parameters.AddWithValue("@MaDonDat",
                    cbMadonthue.SelectedValue.ToString());

                cmd.Parameters.AddWithValue("@NgayThanhToan",
                    DateTime.Today);

                cmd.Parameters.AddWithValue("@HinhThuc",
                    cbHinhthucthanhtoan.Text);

                cmd.Parameters.AddWithValue("@MaNV",
                    cbManhanvien.SelectedValue.ToString());

                cmd.Parameters.AddWithValue("@TongTienGoc",
                    tongTienGoc);

                cmd.Parameters.AddWithValue("@TongPhuPhi",
                    tongPhuPhi);

                cmd.Parameters.AddWithValue("@TienCoc",
                    tienCoc);

                int ketQua = cmd.ExecuteNonQuery();

                return ketQua == 1;
            }
        }
        

        private void btnThanhtoan_Click(object sender, EventArgs e)
        {
            if (sua == true)
            {
                CapNhatHoaDon();
                return;
            }

            try
            {
                // Kiểm tra dữ liệu
                if (KiemTraDuLieu() == false)
                    return;

                // Kiểm tra hóa đơn đã thanh toán
                if (cbTrangthai.Text == "Đã thanh toán")
                {
                    MessageBox.Show(
                        "Hóa đơn này đã được thanh toán!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Kiểm tra trùng khi thêm mới
                if (themMoi == true)
                {
                    string sql;

                    sql = @"SELECT MaThanhToan
            FROM tblThanhToan
            WHERE MaThanhToan = @MaTT
            OR MaBienBanTra = @MaBBT
            OR MaDonDat = @MaDonDat";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, Functions.Conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTT",
                            txtMathanhtoan.Text.Trim());

                        cmd.Parameters.AddWithValue("@MaBBT",
                            cbMabienbantra.SelectedValue.ToString());

                        cmd.Parameters.AddWithValue("@MaDonDat",
                            cbMadonthue.SelectedValue.ToString());

                        object kiemTraTrung = cmd.ExecuteScalar();

                        if (kiemTraTrung != null)
                        {
                            MessageBox.Show(
                                "Hóa đơn đã tồn tại hoặc biên bản đã lập hóa đơn!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                }

                // Tính số tiền cần thanh toán
                soTienCanThanhToan =
                    tongTienGoc + tongPhuPhi - tienCoc;

                string thongBao;

                if (soTienCanThanhToan > 0)
                {
                    thongBao = "Số tiền cần thu: "
                        + soTienCanThanhToan.ToString("N0")
                        + " VNĐ";
                }
                else if (soTienCanThanhToan < 0)
                {
                    thongBao = "Số tiền cần hoàn khách: "
                        + Math.Abs(soTienCanThanhToan).ToString("N0")
                        + " VNĐ";
                }
                else
                {
                    thongBao = "Tiền cọc đã đủ thanh toán.";
                }

                bool ketQua;
                string trangThai;

                // Trường hợp lập hóa đơn mới
                if (themMoi == true)
                {
                    DialogResult result = MessageBox.Show(
                        thongBao
                        + "\n\nYes: Xác nhận đã thu hoặc hoàn tiền"
                        + "\nNo: Lưu hóa đơn chưa thanh toán"
                        + "\nCancel: Hủy thao tác",
                        "Xác nhận thanh toán",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button3);

                    if (result == DialogResult.Cancel)
                        return;

                    if (result == DialogResult.Yes)
                        trangThai = "Đã thanh toán";
                    else
                        trangThai = "Chưa thanh toán";

                    ketQua = LuuHoaDon(trangThai);
                }
                else
                {
                    // Trường hợp hóa đơn đã lập nhưng chưa thanh toán
                    DialogResult result = MessageBox.Show(
                        thongBao
                        + "\nBạn xác nhận đã hoàn tất thanh toán?",
                        "Xác nhận thanh toán",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2);

                    if (result == DialogResult.No)
                        return;

                    trangThai = "Đã thanh toán";

                    ketQua = CapNhatThanhToan();
                }

                // Kiểm tra kết quả thực hiện
                if (ketQua == false)
                {
                    MessageBox.Show(
                        "Không thể lưu hóa đơn. Kiểm tra lại dữ liệu,"
                        + " ngày thanh toán hoặc trạng thái hóa đơn!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (trangThai == "Đã thanh toán")
                {
                    MessageBox.Show(
                        "Thanh toán thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Lưu hóa đơn chưa thanh toán thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                // Khôi phục giao diện ban đầu
                themMoi = false;
                sua = false;

                btnLammoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thanh toán: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMathanhtoan.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn hóa đơn cần sửa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Kiểm tra trạng thái hóa đơn trong CSDL
            string sql;

            sql = @"SELECT TrangThai FROM tblThanhToan
            WHERE MaThanhToan = @MaTT";

            using (SqlCommand cmd =
                new SqlCommand(sql, Functions.Conn))
            {
                cmd.Parameters.AddWithValue(
                    "@MaTT", txtMathanhtoan.Text.Trim());

                string trangThai =
                    Convert.ToString(cmd.ExecuteScalar()).Trim();

                if (trangThai != "Chưa thanh toán")
                {
                    MessageBox.Show(
                        "Hóa đơn không tồn tại hoặc đã thanh toán!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            // Chuyển sang chế độ sửa
            sua = true;
            themMoi = false;

            // Thiết lập trạng thái các nút
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnThanhtoan.Enabled = true;
            btnInhoadon.Enabled = false;
            btnLammoi.Enabled = true;
            btnDong.Enabled = true;

            // Khóa các thông tin không được sửa
            cbManhanvien.Enabled = false;
            cbMabienbantra.Enabled = false;
            cbMadonthue.Enabled = false;
            cbTrangthai.Enabled = false;

            // Cho phép sửa thông tin
            cbHinhthucthanhtoan.Enabled = true;
            mskNgaythanhtoan.ReadOnly = false;

            // Khóa bảng khi đang sửa
            datagridviewChitiettienthuethietbi.Enabled = false;

            // Đổi tên nút để lưu thông tin sửa
            btnThanhtoan.Text = "Lưu";

            cbHinhthucthanhtoan.Focus();
        }
        private void CapNhatHoaDon()
        {
            if (KiemTraDuLieu() == false)
                return;

            string sql;

            sql = @"UPDATE tblThanhToan
            SET NgayThanhToan = @NgayThanhToan,
                HinhThucThanhToan = @HinhThuc
            WHERE MaThanhToan = @MaTT
            AND TrangThai = N'Chưa thanh toán'
            AND EXISTS
            (
                SELECT 1
                FROM tblBienBanTra bb
                WHERE bb.MaBienBanTra =
                      tblThanhToan.MaBienBanTra
                AND CAST(bb.NgayTraThucTe AS DATE)
                    <= @NgayThanhToan
            )";

            DateTime ngayThanhToan = DateTime.ParseExact(
                mskNgaythanhtoan.Text,
                "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture);

            try
            {
                int ketQua;

                using (SqlCommand cmd =
                    new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@NgayThanhToan",
                        ngayThanhToan);

                    cmd.Parameters.AddWithValue("@HinhThuc",
                        cbHinhthucthanhtoan.Text);

                    cmd.Parameters.AddWithValue("@MaTT",
                        txtMathanhtoan.Text.Trim());

                    ketQua = cmd.ExecuteNonQuery();
                }

                if (ketQua == 0)
                {
                    MessageBox.Show(
                        "Không thể sửa hóa đơn. Kiểm tra lại "
                        + "ngày thanh toán hoặc trạng thái hóa đơn!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Cập nhật hóa đơn thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            sua = false;

            btnLammoi_Click(this, EventArgs.Empty);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn hóa đơn chưa
            if (txtMathanhtoan.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Bạn chưa chọn hóa đơn cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // Kiểm tra trạng thái thanh toán
            if (cbTrangthai.Text != "Chưa thanh toán")
            {
                MessageBox.Show(
                    "Chỉ được xóa hóa đơn chưa thanh toán!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Xác nhận xóa
            if (MessageBox.Show(
                "Bạn có muốn xóa hóa đơn này không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2)
                != DialogResult.Yes)
            {
                return;
            }

            string sql;

            sql = @"DELETE FROM tblThanhToan
            WHERE MaThanhToan = @MaTT
            AND TrangThai = N'Chưa thanh toán'";

            int ketQua;

            try
            {
                using (SqlCommand cmd =
                    new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@MaTT",
                        txtMathanhtoan.Text.Trim());

                    ketQua = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Dữ liệu đang được sử dụng, không thể xóa!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);
                }
                else
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }

                return;
            }

            if (ketQua == 0)
            {
                MessageBox.Show(
                    "Hóa đơn không tồn tại hoặc đã thanh toán!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            MessageBox.Show(
                "Xóa hóa đơn thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Làm mới giao diện
            btnLammoi_Click(sender, e);
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
       "Bạn có muốn đóng Form thanh toán không?",
       "Thông báo",
       MessageBoxButtons.YesNo,
       MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private DataTable LayThongTinHoaDon()
        {
            string sql;

            sql = @"SELECT tt.MaThanhToan,
                   tt.MaBienBanTra,
                   tt.MaDonDat,
                   tt.NgayThanhToan,
                   tt.TongTienGoc,
                   tt.TongPhuPhi,
                   tt.TienCocTru,
                   tt.HinhThucThanhToan,
                   tt.TrangThai,
                   kh.MaKH,
                   kh.TenKH,
                   kh.SoDienThoai,
                   kh.DiaChi,
                   nv.TenNV
            FROM tblThanhToan tt
            INNER JOIN tblDonDatThue dd
                ON tt.MaDonDat = dd.MaDonDat
            INNER JOIN tblKhachThue kh
                ON dd.MaKH = kh.MaKH
            INNER JOIN tblTaiKhoan nv
                ON tt.MaNV = nv.MaNV
            WHERE tt.MaThanhToan = @MaTT
            AND tt.TrangThai = N'Đã thanh toán'";

            DataTable table = new DataTable();

            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, Functions.Conn))
            {
                da.SelectCommand.Parameters.Add(
                    "@MaTT", SqlDbType.NVarChar, 10
                ).Value = txtMathanhtoan.Text.Trim();

                da.Fill(table);
            }

            return table;
        }
        private DataTable LayChiTietHoaDon(string maDonDat)
        {
            string sql;

            sql = @"SELECT tb.MaTB,
                   tb.TenTB,
                   ct.GiaThietBi,
                   dd.NgayThue,
                   ISNULL(gh.NgayTraBanDau,
                          dd.NgayTra) AS NgayHenTra
            FROM tblChiTietThue ct
            INNER JOIN tblThietBi tb
                ON ct.MaTB = tb.MaTB
            INNER JOIN tblDonDatThue dd
                ON ct.MaDonDat = dd.MaDonDat
            LEFT JOIN
            (
                SELECT MaDonDat,
                       MIN(NgayTraBanDau) AS NgayTraBanDau
                FROM tblGiaHan
                GROUP BY MaDonDat
            ) gh
                ON dd.MaDonDat = gh.MaDonDat
            WHERE ct.MaDonDat = @MaDonDat
            ORDER BY tb.MaTB";

            DataTable table = new DataTable();

            using (SqlDataAdapter da =
                new SqlDataAdapter(sql, Functions.Conn))
            {
                da.SelectCommand.Parameters.Add(
                    "@MaDonDat", SqlDbType.NVarChar, 10
                ).Value = maDonDat;

                da.Fill(table);
            }

            table.Columns.Add("SoNgayThue", typeof(int));
            table.Columns.Add("ThanhTien", typeof(decimal));

            foreach (DataRow row in table.Rows)
            {
                DateTime ngayThue =
                    Convert.ToDateTime(row["NgayThue"]);

                DateTime ngayHenTra =
                    Convert.ToDateTime(row["NgayHenTra"]);

                int soNgay =
                    (ngayHenTra.Date - ngayThue.Date).Days;

                if (soNgay < 0)
                {
                    throw new Exception(
                        "Ngày hẹn trả không hợp lệ!");
                }

                if (soNgay == 0)
                    soNgay = 1;

                decimal donGia =
                    Convert.ToDecimal(row["GiaThietBi"]);

                row["SoNgayThue"] = soNgay;
                row["ThanhTien"] = donGia * soNgay;
            }

            return table;
        }

        private void btnInhoadon_Click(object sender, EventArgs e)
        {
            if (txtMathanhtoan.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa chọn hóa đơn cần in!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            COMExcel.Application exApp = null;
            COMExcel.Workbook exBook = null;
            COMExcel.Worksheet exSheet = null;

            try
            {
                // Lấy thông tin hóa đơn
                DataTable tblHD = LayThongTinHoaDon();

                if (tblHD.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Chỉ được in hóa đơn đã thanh toán!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DataRow hd = tblHD.Rows[0];

                // Lấy chi tiết thiết bị thuê
                DataTable tblCT = LayChiTietHoaDon(
                    hd["MaDonDat"].ToString());

                if (tblCT.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không có chi tiết thiết bị thuê!");

                    return;
                }

                // Lấy thông tin tiền thanh toán
                decimal tienGoc =
                    Convert.ToDecimal(hd["TongTienGoc"]);

                decimal phuPhi =
                    Convert.ToDecimal(hd["TongPhuPhi"]);

                decimal coc =
                    Convert.ToDecimal(hd["TienCocTru"]);

                decimal thanhToan = tienGoc + phuPhi - coc;

                // Đối chiếu tiền gốc với chi tiết thiết bị
                decimal tongChiTiet = 0;

                foreach (DataRow row in tblCT.Rows)
                {
                    tongChiTiet += Convert.ToDecimal(
                        row["ThanhTien"]);
                }

                if (tongChiTiet != tienGoc)
                {
                    MessageBox.Show(
                        "Tổng tiền chi tiết không khớp với hóa đơn "
                        + "đã lưu. Vui lòng kiểm tra lại dữ liệu!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Khởi tạo Excel
                exApp = new COMExcel.Application();

                exBook = exApp.Workbooks.Add();

                exSheet = (COMExcel.Worksheet)exBook.Worksheets[1];

                exSheet.Name = "HoaDonThanhToan";

                COMExcel.Range exRange;

                // Định dạng chung
                exRange = exSheet.Range["A1", "F30"];

                exRange.Font.Name = "Times New Roman";
                exRange.Font.Size = 12;

                // Thiết lập độ rộng các cột
                exSheet.Range["A:A"].ColumnWidth = 7;
                exSheet.Range["B:B"].ColumnWidth = 15;
                exSheet.Range["C:C"].ColumnWidth = 35;
                exSheet.Range["D:D"].ColumnWidth = 13;
                exSheet.Range["E:E"].ColumnWidth = 18;
                exSheet.Range["F:F"].ColumnWidth = 20;

                // Tên cửa hàng
                exRange = exSheet.Range["A1", "F1"];
                exRange.Merge();

                exRange.Value2 = "CỬA HÀNG CHO THUÊ THIẾT BỊ";
                exRange.Font.Bold = true;
                exRange.Font.Size = 14;

                exRange.HorizontalAlignment =
                    COMExcel.XlHAlign.xlHAlignCenter;

                // Tiêu đề hóa đơn
                exRange = exSheet.Range["A3", "F3"];
                exRange.Merge();

                exRange.Value2 = "HÓA ĐƠN THANH TOÁN";
                exRange.Font.Bold = true;
                exRange.Font.Size = 18;
                exRange.RowHeight = 30;

                exRange.HorizontalAlignment =
                    COMExcel.XlHAlign.xlHAlignCenter;

                // Thông tin hóa đơn
                exSheet.Range["A5", "C5"].Merge();
                exSheet.Range["A5"].Value2 =
                    "Mã thanh toán: " + hd["MaThanhToan"].ToString();

                exSheet.Range["D5", "F5"].Merge();
                exSheet.Range["D5"].Value2 =
                    "Ngày thanh toán: " +
                    Convert.ToDateTime(hd["NgayThanhToan"])
                    .ToString("dd/MM/yyyy");

                exSheet.Range["A6", "C6"].Merge();
                exSheet.Range["A6"].Value2 =
                    "Mã đơn thuê: " + hd["MaDonDat"].ToString();

                exSheet.Range["D6", "F6"].Merge();
                exSheet.Range["D6"].Value2 =
                    "Mã biên bản trả: " +
                    hd["MaBienBanTra"].ToString();

                exSheet.Range["A7", "F7"].Merge();
                exSheet.Range["A7"].Value2 =
                    "Tên khách hàng: " + hd["TenKH"].ToString();

                exSheet.Range["A8", "F8"].Merge();
                exSheet.Range["A8"].Value2 =
                    "Số điện thoại: " +
                    hd["SoDienThoai"].ToString();

                exSheet.Range["A9", "F9"].Merge();
                exSheet.Range["A9"].Value2 =
                    "Địa chỉ: " + hd["DiaChi"].ToString();

                exSheet.Range["A10", "F10"].Merge();
                exSheet.Range["A10"].Value2 =
                    "Nhân viên thanh toán: " +
                    hd["TenNV"].ToString();

                exSheet.Range["A11", "F11"].Merge();
                exSheet.Range["A11"].Value2 =
                    "Hình thức thanh toán: " +
                    hd["HinhThucThanhToan"].ToString();

                // Tiêu đề bảng chi tiết
                exSheet.Cells[13, 1] = "STT";
                exSheet.Cells[13, 2] = "Mã thiết bị";
                exSheet.Cells[13, 3] = "Tên thiết bị";
                exSheet.Cells[13, 4] = "Số ngày";
                exSheet.Cells[13, 5] = "Đơn giá";
                exSheet.Cells[13, 6] = "Thành tiền";

                exRange = exSheet.Range["A13", "F13"];

                exRange.Font.Bold = true;
                exRange.RowHeight = 25;

                exRange.HorizontalAlignment =
                    COMExcel.XlHAlign.xlHAlignCenter;

                // Xuất dữ liệu chi tiết thiết bị
                int dong = 14;

                for (int i = 0; i < tblCT.Rows.Count; i++)
                {
                    exSheet.Cells[dong, 1] = i + 1;

                    exSheet.Cells[dong, 2] =
                        tblCT.Rows[i]["MaTB"].ToString();

                    exSheet.Range["C" + dong].NumberFormat = "@";

                    exSheet.Range["C" + dong].Value2 =
                        tblCT.Rows[i]["TenTB"].ToString();

                    exSheet.Cells[dong, 4] =
                        Convert.ToInt32(tblCT.Rows[i]["SoNgayThue"]);

                    exSheet.Cells[dong, 5] =
                        Convert.ToDouble(tblCT.Rows[i]["GiaThietBi"]);

                    exSheet.Cells[dong, 6] =
                        Convert.ToDouble(tblCT.Rows[i]["ThanhTien"]);

                    dong++;
                }

                // Kẻ khung bảng chi tiết
                exRange = exSheet.Range["A13", "F" + (dong - 1)];

                exRange.Borders.LineStyle =
                    COMExcel.XlLineStyle.xlContinuous;

                exRange.VerticalAlignment =
                    COMExcel.XlVAlign.xlVAlignCenter;

                // Định dạng số tiền
                exSheet.Range["E14", "F" + (dong - 1)]
                    .NumberFormat = "#,##0";

                // Tổng tiền gốc
                exSheet.Range["C" + dong, "E" + dong].Merge();

                exSheet.Cells[dong, 3] = "Tổng tiền gốc:";
                exSheet.Cells[dong, 6] = Convert.ToDouble(tienGoc);

                dong++;

                // Tổng phụ phí
                exSheet.Range["C" + dong, "E" + dong].Merge();

                exSheet.Cells[dong, 3] = "Tổng phụ phí:";
                exSheet.Cells[dong, 6] = Convert.ToDouble(phuPhi);

                dong++;

                // Tiền cọc khấu trừ
                exSheet.Range["C" + dong, "E" + dong].Merge();

                exSheet.Cells[dong, 3] = "Tiền cọc khấu trừ:";
                exSheet.Cells[dong, 6] = Convert.ToDouble(coc);

                dong++;

                // Số tiền thanh toán
                exSheet.Range["C" + dong, "E" + dong].Merge();

                if (thanhToan >= 0)
                    exSheet.Cells[dong, 3] = "Số tiền đã thu thêm:";
                else
                    exSheet.Cells[dong, 3] = "Số tiền đã hoàn khách:";

                exSheet.Cells[dong, 6] =
                    Convert.ToDouble(Math.Abs(thanhToan));

                exSheet.Range["C" + dong, "F" + dong]
                    .Font.Bold = true;

                exSheet.Range["F" + (dong - 3), "F" + dong]
                    .NumberFormat = "#,##0";

                exSheet.Range["C" + (dong - 3), "F" + dong]
                    .Borders.LineStyle =
                    COMExcel.XlLineStyle.xlContinuous;

                // Chữ ký
                dong += 3;

                exSheet.Range["A" + dong, "C" + dong].Merge();
                exSheet.Range["D" + dong, "F" + dong].Merge();

                exSheet.Cells[dong, 1] = "Khách hàng";
                exSheet.Cells[dong, 4] = "Nhân viên thanh toán";

                exRange = exSheet.Range["A" + dong, "F" + dong];

                exRange.Font.Bold = true;

                exRange.HorizontalAlignment =
                    COMExcel.XlHAlign.xlHAlignCenter;

                dong++;

                exSheet.Range["A" + dong, "C" + dong].Merge();
                exSheet.Range["D" + dong, "F" + dong].Merge();

                exSheet.Cells[dong, 1] = "(Ký, ghi rõ họ tên)";
                exSheet.Cells[dong, 4] = "(Ký, ghi rõ họ tên)";

                exRange = exSheet.Range["A" + dong, "F" + dong];

                exRange.Font.Italic = true;

                exRange.HorizontalAlignment =
                    COMExcel.XlHAlign.xlHAlignCenter;

                // Thiết lập trang in
                exSheet.PageSetup.Orientation =
                    COMExcel.XlPageOrientation.xlPortrait;

                exSheet.PageSetup.PaperSize =
                    COMExcel.XlPaperSize.xlPaperA4;

                exSheet.PageSetup.Zoom = false;
                exSheet.PageSetup.FitToPagesWide = 1;
                exSheet.PageSetup.FitToPagesTall = false;

                exSheet.PageSetup.CenterHorizontally = true;

                // Hiển thị Excel
                exApp.Visible = true;
            }
            catch (Exception ex)
            {
                if (exBook != null)
                    exBook.Close(false);

                if (exApp != null)
                    exApp.Quit();

                MessageBox.Show(
                    "Lỗi in hóa đơn: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
    }
    
    
    
    
    
    
    
    
    

