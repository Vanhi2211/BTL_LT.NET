using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLChoThueThietBi.Class
{
    internal class Phiendangnhap
    {
        public static string MaNV = "";
        public static string TenNV = "";
        public static string TenDangNhap = "";
        public static string VaiTro = "";
        public static string TrangThai = "";
        // Kiểm tra đăng nhập 
        public static bool DaDangNhap()
        {
            if (TenDangNhap == "")
                return false; // Chưa đăng nhập
            else
                return true;  // Đã đăng nhập
        }

        // Xóa thông tin khi đăng xuất
        public static void DangXuat()
        {
            MaNV = "";
            TenNV = "";
            TenDangNhap = "";
            VaiTro = "";
            TrangThai = "";
        }
    }
}
