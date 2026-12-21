using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLChoThueThietBi.Class
{
    internal class Phanquyen
    {
        public static bool Admin()
        {
            if (Phiendangnhap.VaiTro == "Admin")
                return true;
            else
                return false;
        }
        public static bool Nhanvienkho()
        {
            if (Phiendangnhap.VaiTro == "Nhân viên kho")
                return true;
            else
                return false;
        }
        public static bool Nhanvienchothue()
        {
            if (Phiendangnhap.VaiTro == "Nhân viên cho thuê")
                return true;
            else
                return false;
        }
        public static bool Ketoan()
        {
            if (Phiendangnhap.VaiTro == "Kế toán")
                return true;
            else
                return false;
        }
        // Quản lý thiết bị: Admin toàn quyền
        public static bool QuanLyThietBi()
        {
            return Admin();
        }

        // Cập nhật tình trạng thiết bị: Admin và nhân viên kho
        public static bool CapNhatTinhTrangThietBi()
        {
            return Admin() || Nhanvienkho();
        }

        // Quản lý khách hàng: chỉ Admin
        public static bool QuanLyKhachHang()
        {
            return Admin();
        }

        // Lập đơn thuê: Admin và nhân viên cho thuê
        public static bool LapDonThue()
        {
            return Admin() || Nhanvienchothue();
        }

        // Bàn giao thiết bị: Admin, nhân viên kho, nhân viên cho thuê
        public static bool BanGiaoThietBi()
        {
            return Admin() || Nhanvienkho() || Nhanvienchothue();
        }

        // Gia hạn thuê: Admin và nhân viên cho thuê
        public static bool GiaHanThue()
        {
            return Admin() || Nhanvienchothue();
        }

        // Nhận trả thiết bị: Admin, nhân viên kho, nhân viên cho thuê
        public static bool NhanTraThietBi()
        {
            return Admin() || Nhanvienkho() || Nhanvienchothue();
        }

        // Thanh toán: Admin và kế toán
        public static bool ThanhToan()
        {
            return Admin() || Ketoan();
        }

        // Quản lý tài khoản: chỉ Admin
        public static bool QuanLyTaiKhoan()
        {
            return Admin();
        }

        // Kiểm tra quyền trước khi thực hiện thao tác
        public static bool YeuCauQuyen(bool coQuyen)
        {
            if (!coQuyen)
            {
                MessageBox.Show(
                    "Bạn không có quyền thực hiện chức năng này!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }

            return true;
        }

        // Kiểm tra có phải Admin không, nếu không thì hiện thông báo
        public static bool YeucauAdmin()
        {
            return YeuCauQuyen(Admin());
        }
    }
}
