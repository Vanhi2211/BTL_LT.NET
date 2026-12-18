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
        // Kiểm tra có phải Admin không, nếu không thì hiện thông báo
        public static bool YeucauAdmin()
        {
            if (Admin() == false)
            {
                MessageBox.Show("Bạn không có quyền thực hiện chức năng này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}
