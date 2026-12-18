using QLChoThueThietBi.FrmBaocao;
using QLChoThueThietBi.FrmGiahan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLChoThueThietBi
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new QLChoThueThietBi.FrmQuanLyKhachHang.FrmQuanLyKhachHang());
        }
    }
}
