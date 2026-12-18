using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QLChoThueThietBi;

namespace QLChoThueThietBi.FrmBaocao
{
    public partial class FrmBaocaothuechuatra : Form
    {
        public FrmBaocaothuechuatra()
        {
            InitializeComponent();
        }

        private void FrmBaocaothuechuatra_Load(object sender, EventArgs e)
        {
            Function.Connect();

            // Load combo khách hàng (có mục Tất cả)
            LoadComboKhachHang();

            // Mặc định khoảng thời gian
            msktungay.Text = DateTime.Now.AddMonths(-1).ToString("dd/MM/yyyy");
            mskdenngay.Text = DateTime.Now.ToString("dd/MM/yyyy");

            // Cấu hình DataGridView
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Gắn sự kiện lọc tự động khi chọn khách hàng hoặc rời ô ngày
            cbokhachhang.SelectedIndexChanged -= cbokhachhang_SelectedIndexChanged;
            cbokhachhang.SelectedIndexChanged += cbokhachhang_SelectedIndexChanged;

            msktungay.Leave -= msktungay_Leave;
            msktungay.Leave += msktungay_Leave;

            mskdenngay.Leave -= mskdenngay_Leave;
            mskdenngay.Leave += mskdenngay_Leave;

            // Load dữ liệu ban đầu
            LoadData();
        }

        private void LoadComboKhachHang()
        {
            string sql = "SELECT MaKH, TenKH FROM tblKhachThue ORDER BY TenKH";
            DataTable dt = Function.GetDataToTable(sql);

            DataRow rowAll = dt.NewRow();
            rowAll["MaKH"] = "ALL";
            rowAll["TenKH"] = "-- Tất cả --";
            dt.Rows.InsertAt(rowAll, 0);

            cbokhachhang.DropDownStyle = ComboBoxStyle.DropDownList;
            cbokhachhang.DataSource = dt;
            cbokhachhang.ValueMember = "MaKH";
            cbokhachhang.DisplayMember = "TenKH";
            cbokhachhang.SelectedIndex = 0;
        }

        private bool TryParseMaskedDate(MaskedTextBox msk, out DateTime result)
        {
            result = DateTime.MinValue;
            msk.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            string rawDigits = msk.Text.Trim();
            msk.TextMaskFormat = MaskFormat.IncludePromptAndLiterals;

            if (string.IsNullOrEmpty(rawDigits))
                return false;

            string formatted = msk.Text.Trim();
            return DateTime.TryParseExact(formatted, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out result);
        }

        private void LoadData()
        {
            try
            {
                DateTime tuNgay, denNgay;

                if (!TryParseMaskedDate(msktungay, out tuNgay))
                {
                    MessageBox.Show("Từ ngày không hợp lệ! Định dạng dd/MM/yyyy", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryParseMaskedDate(mskdenngay, out denNgay))
                {
                    MessageBox.Show("Đến ngày không hợp lệ! Định dạng dd/MM/yyyy", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maKH = "ALL";
                if (cbokhachhang.SelectedValue != null && !(cbokhachhang.SelectedValue is DataRowView))
                {
                    maKH = cbokhachhang.SelectedValue.ToString().Trim();
                }

                // Lấy danh sách đơn thuê chưa có biên bản trả
                string sql = @"
                    SELECT 
                        d.MaDonDat,
                        k.TenKH,
                        k.SoDienThoai,
                        d.NgayThue,
                        d.NgayTra AS NgayTraDuKien,
                        CASE WHEN DATEDIFF(DAY, d.NgayTra, GETDATE()) > 0 
                             THEN DATEDIFF(DAY, d.NgayTra, GETDATE()) ELSE 0 END AS SoNgayTre,
                        d.TienCoc,
                        ISNULL(tt.TrangThai, N'Chưa trả') AS TrangThai
                    FROM tblDonDatThue d
                    INNER JOIN tblKhachThue k ON d.MaKH = k.MaKH
                    LEFT JOIN tblBanGiao bg ON d.MaDonDat = bg.MaDonDat
                    LEFT JOIN tblBienBanTra bb ON bg.MaBanGiao = bb.MaBanGiao
                    LEFT JOIN tblThanhToan tt ON d.MaDonDat = tt.MaDonDat
                    WHERE bb.MaBienBanTra IS NULL";

                if (!string.IsNullOrEmpty(maKH) && maKH != "ALL")
                {
                    sql += " AND d.MaKH = N'" + maKH.Replace("'", "''") + "'";
                }

                sql += " ORDER BY SoNgayTre DESC, d.NgayTra";

                DataTable dt = Function.GetDataToTable(sql);
                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Count > 0)
                {
                    dataGridView1.Columns["MaDonDat"].HeaderText = "Mã đơn";
                    dataGridView1.Columns["TenKH"].HeaderText = "Khách hàng";
                    dataGridView1.Columns["SoDienThoai"].HeaderText = "SĐT";
                    dataGridView1.Columns["NgayThue"].HeaderText = "Ngày thuê";
                    dataGridView1.Columns["NgayTraDuKien"].HeaderText = "Ngày trả DK";
                    dataGridView1.Columns["SoNgayTre"].HeaderText = "Số ngày trễ";
                    dataGridView1.Columns["TienCoc"].HeaderText = "Tiền cọc";
                    dataGridView1.Columns["TrangThai"].HeaderText = "Trạng thái";

                    dataGridView1.Columns["NgayThue"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dataGridView1.Columns["NgayTraDuKien"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dataGridView1.Columns["TienCoc"].DefaultCellStyle.Format = "N0";
                }

                TinhTongThongTin(dt);
                VeBieuDo(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TinhTongThongTin(DataTable dt)
        {
            int tongSoDon = dt != null ? dt.Rows.Count : 0;
            int tongNgayTre = 0;

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (row["SoNgayTre"] != DBNull.Value)
                        tongNgayTre += Convert.ToInt32(row["SoNgayTre"]);
                }
            }

            txttongsodontrehan.Text = tongSoDon.ToString();
            txttongthoigiantre.Text = tongNgayTre.ToString() + " ngày";
            tongtienphattrehan.Text = "0 đ";
        }

        private void VeBieuDo(DataTable dt)
        {
            chart1.Series.Clear();
            chart1.Titles.Clear();

            Series s = new Series("Số ngày trễ")
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                LabelFormat = "0"
            };

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string maDon = row["MaDonDat"].ToString();
                    int soNgay = row["SoNgayTre"] == DBNull.Value ? 0 : Convert.ToInt32(row["SoNgayTre"]);
                    s.Points.AddXY(maDon, soNgay);
                }
            }

            chart1.Series.Add(s);

            string tieuDe = (dt != null && dt.Rows.Count > 0)
                ? "SỐ NGÀY TRỄ HẠN THEO MÃ ĐƠN"
                : "SỐ NGÀY TRỄ HẠN THEO MÃ ĐƠN (KHÔNG CÓ DỮ LIỆU)";

            Title title = new Title(tieuDe)
            {
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            chart1.Titles.Add(title);

            if (chart1.ChartAreas.Count > 0)
            {
                chart1.ChartAreas[0].AxisX.Title = "Mã đơn";
                chart1.ChartAreas[0].AxisY.Title = "Số ngày trễ";
                chart1.ChartAreas[0].AxisX.Interval = 1;
                chart1.ChartAreas[0].AxisY.Minimum = 0;
            }

            if (chart1.Legends.Count > 0)
            {
                chart1.Legends[0].Enabled = true;
                chart1.Legends[0].Docking = Docking.Top;
            }

            chart1.Refresh();
        }

        private void cbokhachhang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbokhachhang.SelectedIndex >= 0 && !(cbokhachhang.SelectedValue is DataRowView))
                LoadData();
        }

        private void msktungay_Leave(object sender, EventArgs e)
        {
            if (TryParseMaskedDate(msktungay, out _))
                LoadData();
        }

        private void mskdenngay_Leave(object sender, EventArgs e)
        {
            if (TryParseMaskedDate(mskdenngay, out _))
                LoadData();
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            msktungay.Text = DateTime.Now.AddMonths(-1).ToString("dd/MM/yyyy");
            mskdenngay.Text = DateTime.Now.ToString("dd/MM/yyyy");
            if (cbokhachhang.Items.Count > 0)
                cbokhachhang.SelectedIndex = 0;

            dataGridView1.DataSource = null;
            txttongsodontrehan.Clear();
            txttongthoigiantre.Clear();
            tongtienphattrehan.Clear();

            LoadData();
        }

        private void btninra_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để in!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PrintDocument printDoc = new PrintDocument();
            printDoc.PrintPage += (s, ev) =>
            {
                ev.Graphics.DrawString("BÁO CÁO THIẾT BỊ CHƯA TRẢ / TRỄ HẠN",
                    new Font("Arial", 15, FontStyle.Bold), Brushes.Black, 40, 25);

                ev.Graphics.DrawString("Ngày in: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") +
                    " | Tổng đơn: " + txttongsodontrehan.Text +
                    " | Tổng ngày trễ: " + txttongthoigiantre.Text,
                    new Font("Arial", 9), Brushes.Black, 40, 58);

                int y = 90;
                int x = 40;
                Font fontHeader = new Font("Arial", 8.5f, FontStyle.Bold);
                Font fontData = new Font("Arial", 8);

                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (!col.Visible) continue;
                    ev.Graphics.DrawString(col.HeaderText, fontHeader, Brushes.Black, x, y);
                    x += 95;
                }

                y += 22;
                int rowCount = 0;
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (rowCount >= 35) break;

                    x = 40;
                    foreach (DataGridViewColumn col in dataGridView1.Columns)
                    {
                        if (!col.Visible) continue;
                        object val = row.Cells[col.Index].Value;
                        string text = "";

                        if (val != null && val != DBNull.Value)
                        {
                            if (val is DateTime dtVal)
                                text = dtVal.ToString("dd/MM/yyyy");
                            else if (col.Name == "TienCoc" && decimal.TryParse(val.ToString(), out decimal tien))
                                text = tien.ToString("N0");
                            else
                                text = val.ToString();
                        }

                        if (text.Length > 14) text = text.Substring(0, 14) + "..";
                        ev.Graphics.DrawString(text, fontData, Brushes.Black, x, y);
                        x += 95;
                    }

                    y += 18;
                    rowCount++;
                }

                if (dataGridView1.Rows.Count > 35)
                {
                    ev.Graphics.DrawString("... (còn " + (dataGridView1.Rows.Count - 35) + " dòng khác)",
                        fontData, Brushes.Gray, 40, y + 8);
                }
            };

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 950,
                Height = 700
            };
            preview.ShowDialog();
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để lưu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV (*.csv)|*.csv",
                FileName = "DanhSachTreHan_" + DateTime.Now.ToString("ddMMyyyy_HHmm") + ".csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                {
                    sw.WriteLine("Mã đơn,Khách hàng,SĐT,Ngày thuê,Ngày trả DK,Số ngày trễ,Tiền cọc,Trạng thái");
                    foreach (DataGridViewRow r in dataGridView1.Rows)
                    {
                        if (r.IsNewRow) continue;
                        sw.WriteLine(string.Format("{0},\"{1}\",{2},{3},{4},{5},{6},\"{7}\"",
                            r.Cells["MaDonDat"].Value,
                            r.Cells["TenKH"].Value,
                            r.Cells["SoDienThoai"].Value,
                            r.Cells["NgayThue"].Value,
                            r.Cells["NgayTraDuKien"].Value,
                            r.Cells["SoNgayTre"].Value,
                            r.Cells["TienCoc"].Value,
                            r.Cells["TrangThai"].Value));
                    }
                }
                MessageBox.Show("Đã lưu danh sách thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
