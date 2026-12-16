using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using System.Windows.SqlClient;


namespace QLChoThueThietBi
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {

        }
        private void CenterMenu()
        {
            if (mnuTrangchu == null)
                return;
            mnuTrangchu.AutoSize = false;
            mnuTrangchu.Height = 40;
            mnuTrangchu.Padding = new Padding(0);
            mnuTrangchu.Margin = new Padding(0);

            var dsMuc = mnuTrangchu.Items.OfType<ToolStripMenuItem>()
                                        .Where(m => m.Visible)
                                        .ToList();
            if (dsMuc.Count == 0)
                return;
            int tongrong = mnuTrangchu.ClientSize.Width;
            int rongmoi = tongrong / dsMuc.Count;
            int phandu = tongrong % dsMuc.Count;

            mnuTrangchu.SuspendLayout();
            for (int i = 0; i < dsMuc.Count; i++)
            {
                var muc = dsMuc[i];
                muc.AutoSize = false;
                int rongact = rongmoi + (i == dsMuc.Count - 1 ? phandu : 0);
                muc.Size = new Size(rongact, mnuTrangchu.Height);
                muc.TextAlign = ContentAlignment.MiddleCenter;

            }
            mnuTrangchu.ResumeLayout(true);



        }

        private void FrmMain_Shown(object sender, EventArgs e)
        {
            CenterMenu();
        }

        private void FrmMain_Resize(object sender, EventArgs e)
        {
            CenterMenu();
        }

        private void tàiKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
    
