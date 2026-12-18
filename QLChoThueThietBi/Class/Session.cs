using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLChoThueThietBi.Class
{
    internal class Session
    {
        public static string MaNV = "";
        public static string TenNV = "";
        public static string TenDangNhap = "";
        public static string VaiTro = "";
        public static string TrangThai = "";

        public static void Reset()
        {
            MaNV = "";
            TenNV = "";
            TenDangNhap = "";
            VaiTro = "";
            TrangThai = "";
        }
    }
}
