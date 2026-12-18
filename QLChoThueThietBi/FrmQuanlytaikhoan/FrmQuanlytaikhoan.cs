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
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
            btnLammoi.Enabled = true;
            btnDong.Enabled = true;
            Load_DataGridView();
            //Functions.FillCombo("select distinct VaiTro from tblTaiKhoan ", cboVaitro, "VaiTro", "VaiTro");
            //Functions.FillCombo("select distinct TrangThai from tblTaiKhoan", cboTrangthai, "TrangThai", "TrangThai");
            cboVaitro.Items.Clear();
            cboVaitro.Items.Add("Admin");
            cboVaitro.Items.Add("Nhân viên kho");
            cboVaitro.Items.Add("Nhân viên cho thuê");
            cboVaitro.Items.Add("Kế toán");
            cboTrangthai.Items.Clear();
            cboTrangthai.Items.Add("Hoạt động");
            cboTrangthai.Items.Add("Đã khóa");
            cboTrangthai.SelectedIndex = -1;
            cboVaitro.SelectedIndex = -1;
            resetvalues();
            cboVaitro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangthai.DropDownStyle = ComboBoxStyle.DropDownList;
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
            btnThem.Enabled = true;
            btnSua.Enabled = true;
            btnLuu.Enabled = false;
            btnLammoi.Enabled = true;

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
            cboVaitro.SelectedIndex = -1;
            cboTrangthai.SelectedIndex = -1;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string sql;
            if (txtManhanvien.Text =="")
            {
                MessageBox.Show("Bạn phải nhập mã nhân viên", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtManhanvien.Focus();
                return;
            }
            if (txtTennhanvien.Text== "")
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên", "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTennhanvien.Focus();
                return;
            }
            if (txtTendangnhap.Text == "")
            {
                MessageBox.Show("Bạn phải nhập tên đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTendangnhap.Focus();
                return;
            }
            if (txtMatkhau.Text == "")
            {
                MessageBox.Show("Bạn phải nhập mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatkhau.Focus();
                return;
            }
            if (cboVaitro.Text == "")
            {
                MessageBox.Show("Bạn phải chọn vai trò", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboVaitro.Focus();
                return;
            }
            if (cboTrangthai.Text == "")
            {
                MessageBox.Show("Bạn phải chọn trạng thái", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTrangthai.Focus();
                return;
            }
            sql = "SELECT MaNV FROM tblTaikhoan WHERE MaNV=N'" +txtManhanvien.Text+ "'";
            if (Class.Functions.CheckKey(sql))
            {
                MessageBox.Show("Mã nhân viên này đã có, bạn phải nhập mã khác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtManhanvien.Focus();
                txtManhanvien.Text = "";
                return;
            }
            sql = "INSERT INTO tblTaikhoan(MaNV, TenNV, TenDangNhap, MatKhau, VaiTro, TrangThai) VALUES (" +
      "N'" + txtManhanvien.Text+ "', " +
      "N'" + txtTennhanvien.Text + "', " +
      "N'" + txtTendangnhap.Text+ "', " +
      "N'" + txtMatkhau.Text + "', " +
      "N'" + cboVaitro.Text+ "', " +
      "N'" + cboTrangthai.Text + "')";
            Class.Functions.RunSql(sql);
            Load_DataGridView();
            resetvalues();
            
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLammoi.Enabled = true;
            btnLuu.Enabled = false;
            txtManhanvien.Enabled = false;
            cboVaitro.Enabled = false;
            cboTrangthai.Enabled = false;
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
         
            string sql;
            if (tblTK.Rows.Count == 0)
            {
                MessageBox.Show("Không còn dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtManhanvien.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn bản ghi nào", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (txtTennhanvien.Text == "")
            {
                MessageBox.Show("Bạn phải nhập tên nhân viên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTennhanvien.Focus();
                return;
            }
            if (txtTendangnhap.Text== "")
            {
                MessageBox.Show("Bạn phải nhập tên đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTendangnhap.Focus();
                return;
            }
            if (txtMatkhau.Text == "")
            {
                MessageBox.Show("Bạn phải nhập mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatkhau.Focus();
                return;
            }
            if (cboVaitro.Text == "")
            {
                MessageBox.Show("Bạn phải chọn vai trò", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboVaitro.Focus();
                return;
            }
            if (cboTrangthai.Text == "")
            {
                MessageBox.Show("Bạn phải chọn trạng thái", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTrangthai.Focus();
                return;
            }
            if(cboTrangthai.Text=="Đã khóa")
            {
                if (MessageBox.Show("Bạn có muốn khóa tài khoản không?","Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                {

                }
                else
                    return;

            }    
            sql = "UPDATE tblTaikhoan SET " +
                  "TenNV = N'" + txtTennhanvien.Text + "', " +
                  "TenDangNhap = N'" + txtTendangnhap.Text+ "', " +
                  "MatKhau = N'" + txtMatkhau.Text+ "', " +
                  "VaiTro = N'" + cboVaitro.Text + "', " +
                  "TrangThai = N'" + cboTrangthai.Text + "' " +
                  "WHERE MaNV = N'" + txtManhanvien.Text  + "'";

            Class.Functions.RunSql(sql);
            Load_DataGridView();
            resetvalues();
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
            btnLammoi.Enabled = true;
            txtManhanvien.Enabled = false;
        }

        private void btnLammoi_Click(object sender, EventArgs e)
        {
            resetvalues();
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
            btnLammoi.Enabled = true;
            txtManhanvien.Enabled = false;
            Load_DataGridView();
        }
    } 
   }



