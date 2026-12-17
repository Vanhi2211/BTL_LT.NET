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



namespace QLChoThueThietBi.FrmQuanlytaikhoan
{
    public partial class FrmQuanlytaikhoan : Form

    {
        DataTable tblTK;
        public FrmQuanlytaikhoan()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmQuanlytaikhoan_Load(object sender, EventArgs e)
        {
            txtManhanvien.Enabled = false;
            btnLuu.Enabled = false;
            Load_DataGridView();
        }
        private void Load_DataGridView()
        {
            string sql;
            sql = " select MaNV, TenNV, TenDangNhap, MatKhau, VaiTro , TrangThai from tblTaiKhoan";
            tblTK = Functions.GetDataToTable(sql);
            dgridQltkhoan.DataSource = tblTK;
            dgridQltkhoan.Columns[0].HeaderText = "Mã nhân viên";
            dgridQltkhoan.Columns[1].HeaderText = "Tên nhân viên";
            dgridQltkhoan.Columns[2].HeaderText = "Tên đăng nhập ";
            dgridQltkhoan.Columns[3].HeaderText = "Mật khẩu";
            dgridQltkhoan.Columns[4].HeaderText = "Vai trò";
            dgridQltkhoan.Columns[5].HeaderText = "Trạng thái";

            dgridQltkhoan.Columns[0].Width = 100;
            dgridQltkhoan.Columns[1].Width = 150;
            dgridQltkhoan.Columns[2].Width = 150;
            dgridQltkhoan.Columns[3].Width = 150;
            dgridQltkhoan.Columns[4].Width = 150;
            dgridQltkhoan.Columns[5].Width = 150;
            dgridQltkhoan.AllowUserToAddRows = false;
            dgridQltkhoan.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void dgridQltkhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgridQltkhoan_Click(object sender, EventArgs e)
        {
            if (btnThem.Enabled == false)
            {
                MessageBox.Show("Đang ở chế độ thêm mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtManhanvien.Focus();
                return;
            }
            if (tblTK.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            txtManhanvien.Text = dgridQltkhoan.CurrentRow.Cells["MaNV"].Value.ToString();
            txtTennhanvien.Text = dgridQltkhoan.CurrentRow.Cells["TenNV"].Value.ToString();
            txtTendangnhap.Text = dgridQltkhoan.CurrentRow.Cells["TenDangNhap"].Value.ToString();
            txtMatkhau.Text = dgridQltkhoan.CurrentRow.Cells["MatKhau"].Value.ToString();
            cboVaitro.Text = dgridQltkhoan.CurrentRow.Cells["VaiTro"].Value.ToString();
            cboTrangthai.Text = dgridQltkhoan.CurrentRow.Cells["TrangThai"].Value.ToString();

            txtManhanvien.Enabled = false;
            btnSua.Enabled = true;

            btnLammoi.Enabled = true;
            btnKhoa.Enabled = true;


        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            btnSua.Enabled = false;
            btnLuu.Enabled = true;
            btnLammoi.Enabled = true;
            btnThem.Enabled = false;
            resetvalues();
            txtManhanvien.Enabled = true;
            txtManhanvien.Focus();

        }
        private void resetvalues()
        {
            txtManhanvien.Text = "";
            txtTennhanvien.Text = "";
            txtTendangnhap.Text = "";
            txtMatkhau.Text = "";
            cboTrangthai.Text = "";
            cboVaitro.Text = "";
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            //string sql, gt;
            //if (txtManhanvien.Text == 0)
            //{
            //    MessageBox.Show("Bạn phải nhập mã nhân viên!", "Thông báo ", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtManhanvien.Focus();
            //    return;
            //}

        } 
     } 
   }



