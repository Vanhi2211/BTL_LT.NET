using QLChoThueThietBi.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLChoThueThietBi.FrmDangNhap
{
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienmk.Checked == true)
                txtMatkhau.UseSystemPasswordChar = false;
            else
                txtMatkhau.UseSystemPasswordChar = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmDangNhap_Load(object sender, EventArgs e)
        {
            txtMatkhau.UseSystemPasswordChar = true;
            txtTendangnhap.Focus();
        }

        private void btnDangnhap_Click(object sender, EventArgs e)
        {
            if (txtTendangnhap.Text== "")
            {
                MessageBox.Show("Bạn phải nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTendangnhap.Focus();
                return;
            }
            if (txtMatkhau.Text.Trim() == "")
            {
                MessageBox.Show("Bạn phải nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatkhau.Focus();
                return;
            }

            string sql;
            sql = "SELECT MaNV, TenNV, TenDangNhap, MatKhau, VaiTro, TrangThai " +
                  "FROM tblTaiKhoan " +
                  "WHERE TenDangNhap = N'" + txtTendangnhap.Text.Trim() + "' " +
                  "AND MatKhau = N'" + txtMatkhau.Text.Trim() + "'";

            DataTable tblTK = Class.Functions.GetDataToTable(sql);

            if (tblTK.Rows.Count == 0)
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatkhau.Text = "";
                txtMatkhau.Focus();
                return;
            }

            string trangthai = tblTK.Rows[0]["TrangThai"].ToString();
            if (trangthai == "Đã khóa")
            {
                MessageBox.Show("Tài khoản này đã bị khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lưu thông tin vào phiên đăng nhập
            Phiendangnhap.MaNV = tblTK.Rows[0]["MaNV"].ToString();
            Phiendangnhap.TenNV = tblTK.Rows[0]["TenNV"].ToString();
            Phiendangnhap.TenDangNhap = tblTK.Rows[0]["TenDangNhap"].ToString();
            Phiendangnhap.VaiTro = tblTK.Rows[0]["VaiTro"].ToString();
            Phiendangnhap.TrangThai= trangthai;

            // Thông báo đăng nhập thành công
            MessageBox.Show("Đăng nhập thành công! Xin chào " + Phiendangnhap.TenNV + " (" + Phiendangnhap.VaiTro + ")",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();
            FrmMain frm = new FrmMain();
            frm.ShowDialog();
            txtMatkhau.Text = "";
            this.Show();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }
    }
  }
