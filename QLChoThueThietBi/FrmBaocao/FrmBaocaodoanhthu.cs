using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QLChoThueThietBi;

namespace QLChoThueThietBi.FrmBaocao
{
    public partial class FrmBaocaodoanhthu : Form
    {
        private DataTable tblDoanhThu;

        public FrmBaocaodoanhthu()
        {
            InitializeComponent();
            KhoiTaoForm();
        }

        private void KhoiTaoForm()
        {
            try
            {
                Function.Connect();
                LoadComboLoaiThietBi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo kết nối/dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txttongphuphi.Enabled = false;
            txttongdoanhthu.Enabled = false;
            txttongsodonphatsinhdt.Enabled = false;

            ResetValues();
        }

        private void LoadComboLoaiThietBi()
        {
            string sql = "SELECT MaNhom, TenNhom FROM tblNhomThietBi";
            DataTable dt = Function.GetDataToTable(sql);

            DataRow rowAll = dt.NewRow();
            rowAll["MaNhom"] = "ALL";
            rowAll["TenNhom"] = "-- Tất cả --";
            dt.Rows.InsertAt(rowAll, 0);

            cboloaithietbi.DataSource = dt;
            cboloaithietbi.ValueMember = "MaNhom";
            cboloaithietbi.DisplayMember = "TenNhom";
            cboloaithietbi.SelectedIndex = 0;
        }

        private void ResetValues()
        {
            msktungay.Text = "";
            mskdenngay.Text = "";
            if (cboloaithietbi.Items.Count > 0)
                cboloaithietbi.SelectedIndex = 0;

            txttongphuphi.Text = "0";
            txttongdoanhthu.Text = "0";
            txttongsodonphatsinhdt.Text = "0";

            dataGridView1.DataSource = null;
            tblDoanhThu = null;

            chartdoanhthu.Series.Clear();
        }

        private void btnthongke_Click(object sender, EventArgs e)
        {
            DateTime tuNgay = DateTime.MinValue;
            DateTime denNgay = DateTime.MaxValue;
            bool coTuNgay = false;
            bool coDenNgay = false;

            string strTuNgay = msktungay.Text.Replace("/", "").Trim();
            if (!string.IsNullOrEmpty(strTuNgay))
            {
                if (!DateTime.TryParseExact(msktungay.Text.Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out tuNgay))
                {
                    MessageBox.Show("Từ ngày không đúng định dạng dd/MM/yyyy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    msktungay.Focus();
                    return;
                }
                coTuNgay = true;
            }

            string strDenNgay = mskdenngay.Text.Replace("/", "").Trim();
            if (!string.IsNullOrEmpty(strDenNgay))
            {
                if (!DateTime.TryParseExact(mskdenngay.Text.Trim(), "dd/MM/yyyy",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out denNgay))
                {
                    MessageBox.Show("Đến ngày không đúng định dạng dd/MM/yyyy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    mskdenngay.Focus();
                    return;
                }
                coDenNgay = true;
            }

            if (coTuNgay && coDenNgay && tuNgay > denNgay)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                msktungay.Focus();
                return;
            }

            string maNhom = (cboloaithietbi.SelectedValue != null) ? cboloaithietbi.SelectedValue.ToString() : "ALL";

            string sql = @"
                SELECT DISTINCT
                    tt.MaThanhToan,
                    ddt.MaDonDat,
                    kh.TenKH,
                    tt.NgayThanhToan,
                    ISNULL(tt.TongTienGoc, 0) AS TongTienGoc,
                    ISNULL(tt.TongPhuPhi, 0) AS TongPhuPhi,
                    (ISNULL(tt.TongTienGoc, 0) + ISNULL(tt.TongPhuPhi, 0)) AS TongThanhToan,
                    tt.TrangThai
                FROM tblThanhtoan tt
                INNER JOIN tblBienBanTra bbt ON tt.MaBienBanTra = bbt.MaBienBanTra
                INNER JOIN tblBanGiao bg ON bbt.MaBanGiao = bg.MaBanGiao
                INNER JOIN tblDonDatThue ddt ON bg.MaDonDat = ddt.MaDonDat
                INNER JOIN tblKhachThue kh ON ddt.MaKH = kh.MaKH
                LEFT JOIN tblChiTietThue ctt ON ddt.MaDonDat = ctt.MaDonDat
                LEFT JOIN tblThietBi tb ON ctt.MaTB = tb.MaTB
                WHERE 1 = 1 ";

            if (coTuNgay)
                sql += " AND CAST(tt.NgayThanhToan AS DATE) >= '" + tuNgay.ToString("yyyy-MM-dd") + "'";

            if (coDenNgay)
                sql += " AND CAST(tt.NgayThanhToan AS DATE) <= '" + denNgay.ToString("yyyy-MM-dd") + "'";

            if (maNhom != "ALL" && !string.IsNullOrEmpty(maNhom))
                sql += " AND tb.MaNhom = N'" + maNhom.Replace("'", "''") + "'";

            sql += " ORDER BY tt.NgayThanhToan ASC";

            try
            {
                tblDoanhThu = Function.GetDataToTable(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dataGridView1.DataSource = tblDoanhThu;

            if (dataGridView1.Columns.Count >= 8)
            {
                dataGridView1.Columns[0].HeaderText = "Mã thanh toán";
                dataGridView1.Columns[1].HeaderText = "Mã đơn đặt";
                dataGridView1.Columns[2].HeaderText = "Khách hàng";
                dataGridView1.Columns[3].HeaderText = "Ngày thanh toán";
                dataGridView1.Columns[4].HeaderText = "Tiền gốc";
                dataGridView1.Columns[5].HeaderText = "Phụ phí";
                dataGridView1.Columns[6].HeaderText = "Tổng thanh toán";
                dataGridView1.Columns[7].HeaderText = "Trạng thái";

                dataGridView1.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
                dataGridView1.Columns[4].DefaultCellStyle.Format = "N0";
                dataGridView1.Columns[5].DefaultCellStyle.Format = "N0";
                dataGridView1.Columns[6].DefaultCellStyle.Format = "N0";
            }

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.EditMode = DataGridViewEditMode.EditProgrammatically;

            decimal tongPhuPhi = 0;
            decimal tongDoanhThu = 0;
            int tongSoDon = tblDoanhThu.Rows.Count;

            foreach (DataRow row in tblDoanhThu.Rows)
            {
                tongPhuPhi += Convert.ToDecimal(row["TongPhuPhi"]);
                tongDoanhThu += Convert.ToDecimal(row["TongThanhToan"]);
            }

            txttongphuphi.Text = tongPhuPhi.ToString("N0");
            txttongdoanhthu.Text = tongDoanhThu.ToString("N0");
            txttongsodonphatsinhdt.Text = tongSoDon.ToString();

            VeBieuDoDoanhThu(tblDoanhThu);

            if (tongSoDon == 0)
            {
                MessageBox.Show("Không có dữ liệu doanh thu phù hợp với điều kiện lọc!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void VeBieuDoDoanhThu(DataTable dt)
        {
            chartdoanhthu.Series.Clear();
            Series series = new Series("Doanh thu");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.LabelFormat = "N0";

            if (dt != null && dt.Rows.Count > 0)
            {
                var nhomTheoNgay = new Dictionary<string, decimal>();
                foreach (DataRow row in dt.Rows)
                {
                    string ngayStr = DateTime.TryParse(row["NgayThanhToan"].ToString(), out DateTime d)
                        ? d.ToString("dd/MM/yyyy")
                        : row["NgayThanhToan"].ToString();

                    decimal tien = Convert.ToDecimal(row["TongThanhToan"]);
                    if (nhomTheoNgay.ContainsKey(ngayStr))
                        nhomTheoNgay[ngayStr] += tien;
                    else
                        nhomTheoNgay[ngayStr] = tien;
                }

                foreach (var item in nhomTheoNgay)
                {
                    series.Points.AddXY(item.Key, item.Value);
                }
            }

            chartdoanhthu.Series.Add(series);
            if (chartdoanhthu.ChartAreas.Count > 0)
            {
                chartdoanhthu.ChartAreas[0].AxisX.Title = "Ngày thanh toán";
                chartdoanhthu.ChartAreas[0].AxisY.Title = "Doanh thu (VNĐ)";
                chartdoanhthu.ChartAreas[0].AxisY.LabelStyle.Format = "N0";
            }
        }

        private void XuatBaoCaoCsv()
        {
            if (tblDoanhThu == null || tblDoanhThu.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có dữ liệu báo cáo để xuất! Vui lòng bấm Thống kê trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "BaoCaoDoanhThu_" + DateTime.Now.ToString("ddMMyyyy_HHmm") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
                    {
                        sw.WriteLine("BÁO CÁO DOANH THU CHO THUÊ THIẾT BỊ");
                        sw.WriteLine("Từ ngày:," + msktungay.Text + ",Đến ngày:," + mskdenngay.Text + ",Loại thiết bị:," + cboloaithietbi.Text);
                        sw.WriteLine("Tổng phụ phí:," + txttongphuphi.Text.Replace(",", "") +
                                     ",Tổng doanh thu:," + txttongdoanhthu.Text.Replace(",", "") +
                                     ",Tổng số đơn phát sinh doanh thu:," + txttongsodonphatsinhdt.Text);
                        sw.WriteLine();
                        sw.WriteLine("Mã thanh toán,Mã đơn đặt,Khách hàng,Ngày thanh toán,Tiền gốc,Phụ phí,Tổng thanh toán,Trạng thái");

                        foreach (DataRow row in tblDoanhThu.Rows)
                        {
                            string ngay = DateTime.TryParse(row["NgayThanhToan"].ToString(), out DateTime d) ? d.ToString("dd/MM/yyyy") : "";
                            sw.WriteLine(string.Format("{0},{1},\"{2}\",{3},{4},{5},{6},\"{7}\"",
                                row["MaThanhToan"], row["MaDonDat"], row["TenKH"], ngay,
                                row["TongTienGoc"], row["TongPhuPhi"], row["TongThanhToan"], row["TrangThai"]));
                        }
                    }
                    MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btninra_Click(object sender, EventArgs e)
        {
            XuatBaoCaoCsv();
        }

        private void btnlammoi_Click(object sender, EventArgs e)
        {
            ResetValues();
        }

        private void btnluu_Click(object sender, EventArgs e)
        {
            XuatBaoCaoCsv();
        }

        private void btndong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmBaocaodoanhthu_Load(object sender, EventArgs e)
        {

        }
    }
}
