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
            return Phiendangnhap.VaiTro == "Admin";
        }

        public static bool Nhanvienkho()
        {
            return Phiendangnhap.VaiTro == "Nhân viên kho";
        }

        public static bool Nhanvienchothue()
        {
            return Phiendangnhap.VaiTro == "Nhân viên cho thuê";
        }

        public static bool Ketoan()
        {
            return Phiendangnhap.VaiTro == "Kế toán";
        }
        public static bool XemThietBi()
        {
            return Admin() || Nhanvienkho()
                || Nhanvienchothue() || Ketoan();
        }

        public static bool QuanLyThietBi()
        {
            return Admin();
        }


        public static bool CapNhatTinhTrangThietBi()
        {
            return Admin() || Nhanvienkho();
        }
        public static bool XemKhachHang()
        {
            return Admin() || Nhanvienkho()
                || Nhanvienchothue() || Ketoan();
        }
        public static bool QuanLyKhachHang()
        {
            return Admin() || Nhanvienchothue();
        }

        public static bool XemDonDatThue()
        {
            return Admin() || Nhanvienkho()
                || Nhanvienchothue() || Ketoan();
        }

        public static bool LapDonThue()
        {
            return Admin() || Nhanvienchothue();
        }

        // Được gia hạn thuê
        public static bool GiaHanThue()
        {
            return Admin() || Nhanvienchothue();
        }

     
        public static bool XemBanGiao()
        {
            return Admin() || Nhanvienkho()
                || Nhanvienchothue() || Ketoan();
        }

        public static bool BanGiaoThietBi()
        {
            return Admin() || Nhanvienkho() || Nhanvienchothue();
        }


        public static bool XemNhanTra()
        {
            return Admin() || Nhanvienkho()
                || Nhanvienchothue() || Ketoan();
        }

       
        public static bool NhanTraThietBi()
        {
            return Admin() || Nhanvienkho() || Nhanvienchothue();
        }

        public static bool XemThanhToan()
        {
            return Admin() || Nhanvienkho()
                || Nhanvienchothue() || Ketoan();
        }

        public static bool ThanhToan()
        {
            return Admin() || Ketoan();
        }
        public static bool BaoCao()
        {
            return Admin() || Ketoan();
        }

        public static bool QuanLyTaiKhoan()
        {
            return Admin();
        }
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

        public static bool YeucauAdmin()
        {
            return YeuCauQuyen(Admin());
        }
    }
}
